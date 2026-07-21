using Microsoft.AspNetCore.Mvc;
using PSEAPrototype.Models.AoT;
using PSEAPrototype.Services.AoT;

namespace PSEAPrototype.Controllers.AoT;

[ApiController]
[Route("api/[controller]")]
public class EpisodesController : ControllerBase
{
    private readonly IEpisodeService _episodeService;

    public EpisodesController(IEpisodeService episodeService)
    {
        _episodeService = episodeService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var episodes = await _episodeService.GetAllAsync();
        return Ok(episodes);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var episode = await _episodeService.GetByIdAsync(id);

        if (episode is null)
            return NotFound(new { message = $"No episode found with ID {id}." });

        return Ok(episode);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Episode episode)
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

        var created = await _episodeService.CreateAsync(episode);
        return CreatedAtAction(nameof(GetById), new { id = created.EpisodeID }, created);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _episodeService.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = $"No episode found with ID {id}." });

        return NoContent();
    }
}
