using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartFleet.Domain;
using SmartFleet.Infrastructure;

namespace SmartFleet.Api.Controllers;
using Microsoft.AspNetCore.Authorization;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ClaimsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ClaimsController(AppDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Claim>>> GetClaims() =>
        await _context.Claims.ToListAsync();

    [HttpPost]
    public async Task<ActionResult<Claim>> CreateClaim(Claim claim)
    {
        _context.Claims.Add(claim);
        await _context.SaveChangesAsync();
        return Ok(claim);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateClaim(int id, Claim claim)
    {
        var existing = await _context.Claims.FindAsync(id);
        if (existing == null) return NotFound();

        existing.VehicleReg = claim.VehicleReg;
        existing.Description = claim.Description;
        existing.EstimatedCost = claim.EstimatedCost;
        existing.Status = claim.Status;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteClaim(int id)
    {
        var claim = await _context.Claims.FindAsync(id);
        if (claim == null) return NotFound();

        _context.Claims.Remove(claim);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}