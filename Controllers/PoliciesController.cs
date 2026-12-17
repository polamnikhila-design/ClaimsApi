using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClaimsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PoliciesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<List<Policy>> GetAll() =>
        await db.Policies.ToListAsync();

    [HttpPost]
    public async Task<IActionResult> Create(Policy policy)
    {
        var exists = await db.Customers.AnyAsync(c => c.Id == policy.CustomerId);
        if (!exists) return BadRequest("Customer not found");

        db.Policies.Add(policy);
        await db.SaveChangesAsync();
        return Ok(policy);
    }
}