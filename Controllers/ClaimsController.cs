using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClaimsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClaimsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<List<Claim>> GetAll() =>
        await db.Claims.ToListAsync();

    [HttpPost]
    public async Task<IActionResult> Create(Claim claim)
    {
        if (claim.Amount <= 0) return BadRequest("Amount must be more than 0");

        var exists = await db.Policies.AnyAsync(p => p.Id == claim.PolicyId);
        if (!exists) return BadRequest("Policy not found");

        claim.Status = "Pending";
        db.Claims.Add(claim);
        await db.SaveChangesAsync();
        return Ok(claim);
    }

    [HttpPut("{id}/approve")]
    public Task<IActionResult> Approve(int id) => Decide(id, "Approved");

    [HttpPut("{id}/reject")]
    public Task<IActionResult> Reject(int id) => Decide(id, "Rejected");

    private async Task<IActionResult> Decide(int id, string status)
    {
        var claim = await db.Claims.FindAsync(id);
        if (claim is null) return NotFound();
        if (claim.Status != "Pending") return BadRequest("Claim already decided");

        claim.Status = status;
        await db.SaveChangesAsync();
        return Ok(claim);
    }
}