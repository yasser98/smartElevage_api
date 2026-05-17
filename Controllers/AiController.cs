using Microsoft.AspNetCore.Mvc;
using smartElevage_api.Data;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json;

namespace smartElevage_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AiController(AppDbContext db, IConfiguration config, HttpClient http) : ControllerBase
{
    [HttpPost("chat/{animalId:guid}")]
    public async Task<IActionResult> Chat(Guid animalId, [FromBody] ChatRequestDto dto)
    {
        // load animal + health records for context
        var animal = await db.Animals
            .Include(a => a.Farmer)
            .Include(a => a.HealthRecords)
            .Include(a => a.QrCode)
            .FirstOrDefaultAsync(a => a.Id == animalId);

        if (animal is null) return NotFound();

        var healthSummary = animal.HealthRecords.Any()
            ? string.Join("\n", animal.HealthRecords.Select(h =>
                $"- {h.RecordType}: {h.Title} on {h.RecordDate}" +
                (h.NextDueDate.HasValue ? $", next due {h.NextDueDate}" : "")))
            : "No health records available.";

        var systemPrompt = $"""
            You are a helpful assistant for Smart Élevage, a livestock marketplace in Morocco.
            A buyer is viewing this animal listing and may ask you questions about it.
            Answer concisely and honestly in the same language the buyer uses (French, Arabic, or English).
            Never invent information not provided below. If you don't know, say so.

            === Animal details ===
            Name: {animal.Name ?? "Not specified"}
            Species: {animal.Species}
            Breed: {animal.Breed ?? "Not specified"}
            Age: {(animal.AgeMonths.HasValue ? $"{animal.AgeMonths} months" : "Not specified")}
            Weight: {(animal.WeightKg.HasValue ? $"{animal.WeightKg} kg" : "Not specified")}
            Gender: {animal.Gender ?? "Not specified"}
            City: {animal.City}
            Price: {animal.Price} MAD
            Status: {animal.Status}
            Description: {animal.Description ?? "None"}
            Seller: {animal.Farmer.FullName} ({animal.Farmer.City})

            === Health records ===
            {healthSummary}
            """;

        var messages = dto.History
            .Select(m => new { role = m.Role, content = m.Content })
            .ToList();

        messages.Add(new { role = "user", content = dto.Message });

        var payload = new
        {
            model = "claude-sonnet-4-20250514",
            max_tokens = 1000,
            system = systemPrompt,
            messages
        };

        var apiKey = config["Anthropic:ApiKey"];
        http.DefaultRequestHeaders.Clear();
        http.DefaultRequestHeaders.Add("x-api-key", apiKey);
        http.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");

        var res = await http.PostAsJsonAsync(
            "https://api.anthropic.com/v1/messages", payload);

        if (!res.IsSuccessStatusCode)
            return StatusCode(500, new { message = "AI service error." });

        var json = await res.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(json);
        var text = doc.RootElement
            .GetProperty("content")[0]
            .GetProperty("text")
            .GetString();

        return Ok(new { reply = text });
    }
}

public record ChatRequestDto(
    string Message,
    List<ChatMessageDto> History
);

public record ChatMessageDto(string Role, string Content);