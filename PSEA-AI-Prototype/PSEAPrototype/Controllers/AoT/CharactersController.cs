using Microsoft.AspNetCore.Mvc;
using PSEAPrototype.Models.AoT;
using PSEAPrototype.Services.AoT;

namespace PSEAPrototype.Controllers.AoT;

[ApiController]
[Route("api/[controller]")]
public class CharactersController : ControllerBase
{
    private readonly ICharacterService _characterService;

    public CharactersController(ICharacterService characterService)
    {
        _characterService = characterService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var characters = await _characterService.GetAllAsync();
        return Ok(characters);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var character = await _characterService.GetByIdAsync(id);

        if (character is null)
            return NotFound(new { message = $"No character found with ID {id}." });

        return Ok(character);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Character character)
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

        var created = await _characterService.CreateAsync(character);
        return CreatedAtAction(nameof(GetById), new { id = created.CharacterID }, created);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _characterService.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = $"No character found with ID {id}." });

        return NoContent();
    }

    [HttpPost("{id}/image")]
    public async Task<IActionResult> UploadImage(int id, IFormFile file)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { message = "An image file is required." });

        using var stream = new MemoryStream();
        await file.CopyToAsync(stream);

        var image = await _characterService.UploadImageAsync(id, stream.ToArray(), file.ContentType);

        if (image is null)
            return NotFound(new { message = $"No character found with ID {id}." });

        return Ok(new { image.ImageID, image.CharacterID, image.ContentType, image.UploadedAt });
    }

    [HttpGet("{id}/image")]
    public async Task<IActionResult> GetImage(int id)
    {
        var image = await _characterService.GetImageAsync(id);

        if (image is null)
            return NotFound(new { message = $"No image found for character ID {id}." });

        return File(image.ImageData, image.ContentType);
    }
}
