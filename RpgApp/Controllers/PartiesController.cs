using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RpgApp.Data;
using RpgApp.Shared.Exceptions;
using RpgApp.Shared.Models;

namespace RpgApp.Controllers;

[ApiController]
[Route("api/[controller]")]
[AutoValidateAntiforgeryToken]
public class PartiesController : ControllerBase
{
    private readonly AppDbContext _db;

    public PartiesController(AppDbContext db) { _db = db; }

    // GET api/parties
    [HttpGet]
    public async Task<ActionResult<List<Party>>> GetAll()
    {
        List<Party> parties = await _db.Parties
            .Include(p => p.Members)
            .OrderBy(p => p.Name)
            .ToListAsync();
        
        return parties;
    }

    // GET api/parties/#
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Party>> GetById(int id)
    {
        Party? party = await _db.Parties
            .Include(p => p.Members)
            .FirstOrDefaultAsync(p => p.Id == id);
        
        if (party == null)
            return NotFound();
        
        return party;
    }

    // POST api/parties
    [HttpPost]
    public async Task<ActionResult<Party>> Create(Party party)
    {
        party.Id = 0;
        party.Members.Clear();
        
        _db.Parties.Add(party);
        await _db.SaveChangesAsync();

        return party;
    }

    // PUT api/parties/#
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Party party)
    {
        if (id != party.Id) 
            return BadRequest("ID in the URL does not match ID in the body.");
        
        Party? partyInDb = await _db.Parties.FindAsync(party.Id);
        if (partyInDb == null)
            return  NotFound();
        
        partyInDb.Name =  party.Name;
        partyInDb.Description = party.Description;
        
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE api/parties/#
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        Party? partyInDb = await _db.Parties.FindAsync(id);
        if (partyInDb == null)
            return  NotFound();
        
        _db.Parties.Remove(partyInDb);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return BadRequest("This party has fought battles and cannot be deleted.");
        }

        return NoContent();
    }

    // POST api/parties/#/members/#
    [HttpPost("{id:int}/members/{characterId:int}")]
    public async Task<IActionResult> AddMember(int id, int characterId)
    {
        Party? party = await _db.Parties.Include(p => p.Members).FirstOrDefaultAsync(p => p.Id == id);
        Character? character = await _db.Characters.FindAsync(characterId);
        
        if (party == null || character == null)
            return NotFound("Party or Character not found.");

        if (character.PartyId != null &&  character.PartyId != party.Id)
            return BadRequest($"{character.Name} is already in another party.");

        try { party.AddMember(character); }
        catch (GameException ex) { return BadRequest(ex.Message); }

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE api/parties/#/members/#
    [HttpDelete("{id:int}/members/{characterId:int}")]
    public async Task<IActionResult> RemoveMember(int id, int characterId)
    {
        Party? party = await _db.Parties.Include(p => p.Members).FirstOrDefaultAsync(p => p.Id == id);

        if (party == null)
            return NotFound();

        Character? character = party.Members.FirstOrDefault(c => c.Id == characterId);
        if (character == null)
            return NotFound();

        party.RemoveMember(character);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}