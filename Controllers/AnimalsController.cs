using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using smartElevage_api.Data;
using smartElevage_api.DTOs.Animals;
using smartElevage_api.Entities;
using smartElevage_api.Services;

namespace smartElevage_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnimalsController(
    AppDbContext db,
    FileUploadService uploadService,
    QrCodeService qrService) : ControllerBase
{
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // GET /api/animals?city=Casablanca&species=ovin&minPrice=500&maxPrice=5000
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? city,
        [FromQuery] string? species,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice)
    {
        var query = db.Animals
            .Include(a => a.Farmer)
            .Include(a => a.AnimalMedia)
            .Include(a => a.QrCode)
            .Where(a => a.Status == "available")
            .AsQueryable();

        if (!string.IsNullOrEmpty(city))
            query = query.Where(a => a.City.ToLower() == city.ToLower());
        if (!string.IsNullOrEmpty(species))
            query = query.Where(a => a.Species.ToLower() == species.ToLower());
        if (minPrice.HasValue)
            query = query.Where(a => a.Price >= minPrice.Value);
        if (maxPrice.HasValue)
            query = query.Where(a => a.Price <= maxPrice.Value);

        var animals = await query
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => ToDto(a))
            .ToListAsync();

        return Ok(animals);
    }

    // GET /api/animals/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var animal = await db.Animals
            .Include(a => a.Farmer)
            .Include(a => a.AnimalMedia)
            .Include(a => a.QrCode)
            .Include(a => a.HealthRecords)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (animal is null) return NotFound();
        return Ok(ToDto(animal));
    }

    // GET /api/animals/qr/{code} — public, no auth needed
    [HttpGet("qr/{code}")]
    public async Task<IActionResult> GetByQrCode(string code)
    {
        var animal = await db.Animals
            .Include(a => a.Farmer)
            .Include(a => a.AnimalMedia)
            .Include(a => a.QrCode)
            .Include(a => a.HealthRecords)
            .FirstOrDefaultAsync(a => a.QrCode != null && a.QrCode.Code == code);

        if (animal is null) return NotFound();
        return Ok(ToDto(animal));
    }

    // GET /api/animals/my — farmer's own animals
    [HttpGet("my")]
    [Authorize(Roles = "farmer")]
    public async Task<IActionResult> GetMyAnimals()
    {
        var animals = await db.Animals
            .Include(a => a.AnimalMedia)
            .Include(a => a.QrCode)
            .Include(a => a.Farmer)
            .Where(a => a.FarmerId == CurrentUserId)
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => ToDto(a))
            .ToListAsync();

        return Ok(animals);
    }

    // POST /api/animals
    [HttpPost]
    [Authorize(Roles = "farmer")]
    public async Task<IActionResult> Create(CreateAnimalDto dto)
    {
        var animal = new Animal
        {
            Id = Guid.NewGuid(),
            FarmerId = CurrentUserId,
            Species = dto.Species,
            Name = dto.Name,
            Breed = dto.Breed,
            AgeMonths = dto.AgeMonths,
            WeightKg = dto.WeightKg,
            Gender = dto.Gender,
            City = dto.City,
            Price = dto.Price,
            Description = dto.Description,
            Status = "available",
            CreatedAt = DateTime.UtcNow
        };

        // Generate QR code
        var (code, publicUrl) = qrService.Generate(animal.Id);
        animal.QrCode = new QrCode
        {
            Id = Guid.NewGuid(),
            AnimalId = animal.Id,
            Code = code,
            PublicUrl = publicUrl,
            GeneratedAt = DateTime.UtcNow
        };

        db.Animals.Add(animal);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = animal.Id }, ToDto(animal));
    }

    // PUT /api/animals/{id}
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "farmer")]
    public async Task<IActionResult> Update(Guid id, UpdateAnimalDto dto)
    {
        var animal = await db.Animals.FirstOrDefaultAsync(
            a => a.Id == id && a.FarmerId == CurrentUserId);

        if (animal is null) return NotFound();

        if (dto.Name != null) animal.Name = dto.Name;
        if (dto.Breed != null) animal.Breed = dto.Breed;
        if (dto.AgeMonths.HasValue) animal.AgeMonths = dto.AgeMonths;
        if (dto.WeightKg.HasValue) animal.WeightKg = dto.WeightKg;
        if (dto.Gender != null) animal.Gender = dto.Gender;
        if (dto.City != null) animal.City = dto.City;
        if (dto.Price.HasValue) animal.Price = dto.Price.Value;
        if (dto.Description != null) animal.Description = dto.Description;
        if (dto.Status != null) animal.Status = dto.Status;

        await db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/animals/{id}
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "farmer")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var animal = await db.Animals.FirstOrDefaultAsync(
            a => a.Id == id && a.FarmerId == CurrentUserId);

        if (animal is null) return NotFound();

        db.Animals.Remove(animal);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // POST /api/animals/{id}/media
    [HttpPost("{id:guid}/media")]
    [Authorize(Roles = "farmer")]
    public async Task<IActionResult> UploadMedia(Guid id, [FromForm] List<IFormFile> files)
    {
        if (files == null || files.Count == 0)
            return BadRequest("No files provided.");

        var animal = await db.Animals.FirstOrDefaultAsync(
            a => a.Id == id && a.FarmerId == CurrentUserId);

        if (animal is null) return NotFound();

        var displayOrder = await db.AnimalMedia.CountAsync(m => m.AnimalId == id);
        var urls = new List<string>();

        foreach (var file in files)
        {
            if (file == null || file.Length == 0) continue;

            var isVideo = file.ContentType?.StartsWith("video/") ?? false;
            var url = await uploadService.SaveFileAsync(file);
            urls.Add(url);

            var media = new AnimalMedium
            {
                Id = Guid.NewGuid(),
                AnimalId = id,
                Url = url,
                MediaType = isVideo ? "video" : "photo",
                DisplayOrder = displayOrder++
            };

            db.AnimalMedia.Add(media);
        }

        await db.SaveChangesAsync();

        return Ok(new { urls });
    }

    // GET /api/animals/{id}/qr/image — returns QR code as PNG
    [HttpGet("{id:guid}/qr/image")]
    [Authorize]
    public async Task<IActionResult> GetQrImage(Guid id)
    {
        var qr = await db.QrCodes.FirstOrDefaultAsync(q => q.AnimalId == id);
        if (qr is null) return NotFound();

        var imageBytes = qrService.GenerateQrImage(qr.PublicUrl);
        return File(imageBytes, "image/png");
    }

    // Helper — map Animal entity to response DTO
    private static AnimalResponseDto ToDto(Animal a) => new(
        a.Id,
        a.Species,
        a.Name,
        a.Breed,
        a.AgeMonths,
        a.WeightKg,
        a.Gender,
        a.City,
        a.Price,
        a.Status,
        a.Description,
        a.Farmer?.FullName ?? "",
        a.QrCode?.PublicUrl,
        a.AnimalMedia?.Where(m => m.MediaType == "photo").Select(m => m.Url).ToList() ?? [],
        a.CreatedAt
    );
}