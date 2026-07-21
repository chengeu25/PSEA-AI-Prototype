using Microsoft.AspNetCore.Mvc;
using PSEAPrototype.Models.AoT;
using PSEAPrototype.Services.AoT;

namespace PSEAPrototype.Controllers.AoT;

[ApiController]
[Route("api/[controller]")]
public class StoryArcsController : ControllerBase
{
    private readonly IStoryArcService _storyArcService;

    public StoryArcsController(IStoryArcService storyArcService)
    {
        _storyArcService = storyArcService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var storyArcs = await _storyArcService.GetAllAsync();
        return Ok(storyArcs);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var storyArc = await _storyArcService.GetByIdAsync(id);

        if (storyArc is null)
            return NotFound(new { message = $"No story arc found with ID {id}." });

        return Ok(storyArc);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] StoryArc storyArc)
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

        var created = await _storyArcService.CreateAsync(storyArc);
        return CreatedAtAction(nameof(GetById), new { id = created.ArcID }, created);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _storyArcService.DeleteAsync(id);

        return result switch
        {
            DeleteOutcome.NotFound => NotFound(new { message = $"No story arc found with ID {id}." }),
            DeleteOutcome.Conflict => Conflict(new { message = "This story arc is still assigned to one or more episodes and cannot be deleted." }),
            _ => NoContent()
        };
    }
}
