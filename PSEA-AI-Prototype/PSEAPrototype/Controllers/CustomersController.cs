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
            return BadRequest(ModelState);

        var created = await _customerService.CreateAsync(customer);
        return CreatedAtAction(nameof(GetAll), new { id = created.CustomerID }, created);
    }
}
