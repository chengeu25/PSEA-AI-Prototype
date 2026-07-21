using Microsoft.AspNetCore.Mvc;
using PSEAPrototype.Models.AoT;
using PSEAPrototype.Services.AoT;

namespace PSEAPrototype.Controllers.AoT;

[ApiController]
[Route("api/[controller]")]
public class SeasonsController : ControllerBase
{
    private readonly ISeasonService _seasonService;

    public SeasonsController(ISeasonService seasonService)
    {
        _seasonService = seasonService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var seasons = await _seasonService.GetAllAsync();
        return Ok(seasons);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var season = await _seasonService.GetByIdAsync(id);

        if (season is null)
            return NotFound(new { message = $"No season found with ID {id}." });

        return Ok(season);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Season season)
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

        var created = await _seasonService.CreateAsync(season);
        return CreatedAtAction(nameof(GetById), new { id = created.SeasonID }, created);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _seasonService.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = $"No season found with ID {id}." });

        return NoContent();
    }
}
