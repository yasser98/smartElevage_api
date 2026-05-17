using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using smartElevage_api.Data;
using smartElevage_api.DTOs.Health;
using smartElevage_api.Entities;

namespace smartElevage_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthRecordsController(AppDbContext db) : ControllerBase
{
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // GET /api/healthrecords/animal/{animalId} — public, shown on QR page
    [HttpGet("animal/{animalId:guid}")]
    public async Task<IActionResult> GetByAnimal(Guid animalId)
    {
        var records = await db.HealthRecords
            .Where(h => h.AnimalId == animalId)
            .OrderByDescending(h => h.RecordDate)
            .Select(h => ToDto(h))
            .ToListAsync();

        return Ok(records);
    }

    // POST /api/healthrecords — farmer only
    [HttpPost]
    [Authorize(Roles = "farmer")]
    public async Task<IActionResult> Create(CreateHealthRecordDto dto)
    {
        // make sure animal belongs to this farmer
        var animal = await db.Animals.FirstOrDefaultAsync(
            a => a.Id == dto.AnimalId && a.FarmerId == CurrentUserId);

        if (animal is null) return NotFound(new { message = "Animal not found." });

        var record = new HealthRecord
        {
            Id = Guid.NewGuid(),
            AnimalId = dto.AnimalId,
            RecordType = dto.RecordType,
            Title = dto.Title,
            Notes = dto.Notes,
            RecordDate = dto.RecordDate,
            NextDueDate = dto.NextDueDate
        };

        db.HealthRecords.Add(record);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetByAnimal),
            new { animalId = dto.AnimalId }, ToDto(record));
    }

    // PUT /api/healthrecords/{id}
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "farmer")]
    public async Task<IActionResult> Update(Guid id, CreateHealthRecordDto dto)
    {
        var record = await db.HealthRecords
            .Include(h => h.Animal)
            .FirstOrDefaultAsync(h => h.Id == id
                && h.Animal.FarmerId == CurrentUserId);

        if (record is null) return NotFound();

        record.RecordType = dto.RecordType;
        record.Title = dto.Title;
        record.Notes = dto.Notes;
        record.RecordDate = dto.RecordDate;
        record.NextDueDate = dto.NextDueDate;

        await db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/healthrecords/{id}
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "farmer")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var record = await db.HealthRecords
            .Include(h => h.Animal)
            .FirstOrDefaultAsync(h => h.Id == id
                && h.Animal.FarmerId == CurrentUserId);

        if (record is null) return NotFound();

        db.HealthRecords.Remove(record);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private static HealthRecordResponseDto ToDto(HealthRecord h) => new(
        h.Id,
        h.AnimalId,
        h.RecordType,
        h.Title,
        h.Notes,
        h.RecordDate,
        h.NextDueDate
    );
}