using Microsoft.AspNetCore.Mvc;
using PSEAPrototype.Models.AoT;
using PSEAPrototype.Services.AoT;

namespace PSEAPrototype.Controllers.AoT;

[ApiController]
[Route("api/[controller]")]
public class FactionsController : ControllerBase
{
    private readonly IFactionService _factionService;

    public FactionsController(IFactionService factionService)
    {
        _factionService = factionService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var factions = await _factionService.GetAllAsync();
        return Ok(factions);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var faction = await _factionService.GetByIdAsync(id);

        if (faction is null)
            return NotFound(new { message = $"No faction found with ID {id}." });

        return Ok(faction);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Faction faction)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(entry => entry.Value?.Errors.Count > 0)
                .ToDictionary(
                    entry => entry.Key,
                    entry => entry.Value!.Errors.First().ErrorMessage);

            return BadRequest(new { errors });
        }

        var created = await _factionService.CreateAsync(faction);
        return CreatedAtAction(nameof(GetById), new { id = created.FactionID }, created);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _factionService.DeleteAsync(id);

        return result switch
        {
            DeleteOutcome.NotFound => NotFound(new { message = $"No faction found with ID {id}." }),
            DeleteOutcome.Conflict => Conflict(new { message = "This faction is still assigned to one or more characters and cannot be deleted." }),
            _ => NoContent()
        };
    }
}
