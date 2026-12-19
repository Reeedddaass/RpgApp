using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RpgApp.Data;
using RpgApp.Services;
using RpgApp.Shared.Exceptions;
using RpgApp.Shared.Interfaces;
using RpgApp.Shared.Models;

namespace RpgApp.Controllers;

[ApiController]
[Route("api/[controller]")]
[AutoValidateAntiforgeryToken]
public class BattlesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IBattleSimulator _simulator;

    public BattlesController(AppDbContext db, IBattleSimulator simulator)
    {
        _db = db;
        _simulator = simulator;
    }

    // GET api/battles
    [HttpGet]
    public async Task<ActionResult<List<Battle>>> GetAll()
    {
        var battle = await _db.Battles
            .Include(b => b.PartyA)
            .Include(b => b.PartyB)
            .OrderByDescending(b => b.Date)
            .ToListAsync();

        return battle;
    }

    // GET api/battles/#
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Battle>> GetById(int id)
    {
        var battle = await _db.Battles
            .Include(b => b.PartyA)
            .Include(b => b.PartyB)
            .Include(b => b.Rounds.OrderBy(r => r.RoundNumber))
            .FirstOrDefaultAsync(b => b.Id == id);

        if (battle == null) return NotFound();

        return battle;
    }

    // GET api/battles/#/pdf
    [HttpGet("{id:int}/pdf")]
    public async Task<IActionResult> GetPdf(int id)
    {
        var battle = await _db.Battles
            .Include(b => b.PartyA)
            .Include(b => b.PartyB)
            .Include(b => b.Rounds.OrderBy(r => r.RoundNumber))
            .FirstOrDefaultAsync(b => b.Id == id);

        if (battle == null)
            return NotFound();

        var pdf = BattleReportPdf.Generate(battle);
        return File(pdf, "application/pdf", $"battle-{id}.pdf");
    }

    // POST api/battles
    [HttpPost]
    public async Task<ActionResult<Battle>> Start(StartBattleRequest request)
    {
        if (request.PartyAId == request.PartyBId)
            return BadRequest("A party cannot fight itself");

        var partyA = await _db.Parties.Include(p => p.Members).FirstOrDefaultAsync(p => p.Id == request.PartyAId);
        var partyB = await _db.Parties.Include(p => p.Members).FirstOrDefaultAsync(p => p.Id == request.PartyBId);

        if (partyA == null) return NotFound("Party A not found");
        if (partyB == null) return NotFound("Party B not found");

        Battle battle;
        try
        {
            battle = _simulator.Simulate(partyA, partyB, Random.Shared.Next());
        }
        catch (GameException ex)
        {
            return BadRequest(ex.Message);
        }

        foreach (var character in partyA.Members) character.RestoreToFull();
        foreach (var character in partyB.Members) character.RestoreToFull();

        _db.Battles.Add(battle);
        await _db.SaveChangesAsync();

        return battle;
    }

    // DELETE api/battles/#
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var battle = await _db.Battles.FindAsync(id);
        if (battle == null)
            return NotFound();

        _db.Battles.Remove(battle);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}