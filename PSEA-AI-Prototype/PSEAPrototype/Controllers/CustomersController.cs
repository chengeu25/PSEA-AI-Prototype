using Microsoft.AspNetCore.Mvc;
using PSEAPrototype.Models;
using PSEAPrototype.Services;

namespace PSEAPrototype.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var customers = await _customerService.GetAllAsync();
        return Ok(customers);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Customer customer)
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

        var result = await _customerService.CreateAsync(customer);

        if (!result.Success)
            return Conflict(new { message = result.ErrorMessage });

        return CreatedAtAction(nameof(GetAll), new { id = result.Customer!.CustomerID }, result.Customer);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _customerService.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
