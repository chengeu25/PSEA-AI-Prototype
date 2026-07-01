using Microsoft.AspNetCore.Mvc;
using PSEAPrototype.Models;
using PSEAPrototype.Services;

namespace PSEAPrototype.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CodeGenerationController : ControllerBase
{
    private readonly IClaudeService _claude;

    public CodeGenerationController(IClaudeService claude)
    {
        _claude = claude;
    }

    [HttpPost]
    public async Task<IActionResult> Generate([FromBody] CodeGenerationRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (string.IsNullOrWhiteSpace(request.Requirement))
            return BadRequest(new { error = "Requirement cannot be empty." });

        try
        {
            var result = await _claude.GenerateAsync(request.Requirement);
            return Ok(new { result });
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(502, new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "An unexpected error occurred.", detail = ex.Message });
        }
    }
}
