using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RpgApp.Data;
using RpgApp.Shared.Exceptions;
using RpgApp.Shared.Models;

namespace RpgApp.Controllers;

[ApiController]
[Route("api/[controller]")]
[AutoValidateAntiforgeryToken]
public class CharactersController : ControllerBase
{
    private readonly AppDbContext _db;

    public CharactersController(AppDbContext db)
    {
        _db = db;
    }

    // GET api/characters
    [HttpGet]
    public async Task<ActionResult<List<Character>>> GetAll()
    {
        var characters = await _db.Characters
            .OrderBy(c => c.Name)
            .ToListAsync();

        return characters;
    }

    // GET api/characters/#
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Character>> GetById(int id)
    {
        var character = await _db.Characters.FindAsync(id);

        if (character == null)
            return NotFound();

        return character;
    }

    // POST api/characters
    [HttpPost]
    public async Task<ActionResult<Character>> Create(Character character)
    {
        try
        {
            character.ValidatePointAllocation();
        }
        catch (GameException ex)
        {
            return BadRequest(ex.Message);
        }

        character.Id = 0;
        character.CreatedAt = DateTime.UtcNow;
        character.PartyId = null;
        character.RestoreToFull();

        _db.Characters.Add(character);
        await _db.SaveChangesAsync();

        return character;
    }

    // PUT api/characters/#
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Character character)
    {
        if (id != character.Id)
            return BadRequest("ID in the URL does not match ID in the body.");

        var existing = await _db.Characters.FindAsync(id);
        if (existing == null)
            return NotFound();

        if (existing.GetType() != character.GetType())
            return BadRequest("Character class cannot be changed.");

        try
        {
            character.ValidatePointAllocation();
        }
        catch (GameException ex)
        {
            return BadRequest(ex.Message);
        }

        character.CreatedAt = existing.CreatedAt;
        character.PartyId = existing.PartyId;

        _db.Entry(existing).CurrentValues.SetValues(character);
        existing.RestoreToFull();

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE api/characters/#
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var character = await _db.Characters.FindAsync(id);
        if (character == null)
            return NotFound();

        _db.Characters.Remove(character);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}