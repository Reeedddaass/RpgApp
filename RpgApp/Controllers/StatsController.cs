using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RpgApp.Data;
using RpgApp.Shared.Enums;
using RpgApp.Shared.Models;

namespace RpgApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatsController : ControllerBase
{
    private readonly AppDbContext _db;

    public StatsController(AppDbContext db)
    {
        _db = db;
    }

    // GET api/stats
    [HttpGet]
    public async Task<ActionResult<BattleStats>> Get()
    {
        List<Battle> battles = await _db.Battles.ToListAsync();
        List<BattleRound> rounds = await _db.BattleRounds.ToListAsync();
        List<Character> characters = await _db.Characters.ToListAsync();
        List<Party> parties = await _db.Parties.ToListAsync();

        var stats = new BattleStats
        {
            // ============= Aggregations =============
            TotalBattles = battles.Count,
            TotalAttacks = rounds.Count,
            AverageAttacksPerBattle = battles.Count == 0
                ? 0
                : Math.Round(battles.Average(b => rounds.Count(r => r.BattleId == b.Id)), 1),
            HighestHit = rounds.Count == 0 ? 0 : rounds.Max(r => r.Damage)
        };

        // ============= Damage by class =============
        var classGroups =
            from r in rounds
            group r by r.AttackerClass into g
            select new
            {
                ClassName = g.Key,
                Attacks = g.Count(),
                Hits = g.Count(x => x.IsHit),
                Crits = g.Count(x => x.IsCritical),
                Damage = g.Sum(x => x.Damage)
            };

        stats.Classes = classGroups
            .OrderByDescending(c => c.Damage)
            .Select(c => new ClassStats
            {
                ClassName = c.ClassName,
                Attacks = c.Attacks,
                HitRate = c.Attacks == 0 ? 0 : Math.Round(100.0 * c.Hits / c.Attacks, 1),
                CriticalHits = c.Crits,
                TotalDamage = c.Damage
            })
            .ToList();

        // ============= Top damage dealers =============
        var dealers =
            from r in rounds
            join c in characters on r.AttackerId equals c.Id
            group r by new { c.Id, c.Name, c.ClassName } into g
            select new
            {
                g.Key.Name,
                g.Key.ClassName,
                TotalDamage = g.Sum(x => x.Damage),
                BattlesFought = g.Select(x => x.BattleId).Distinct().Count()
            };

        stats.TopDamageDealers = dealers
            .OrderByDescending(d => d.TotalDamage)
            .Take(5)
            .Select(d => new DamageDealer
            {
                Name = d.Name,
                ClassName = d.ClassName,
                TotalDamage = d.TotalDamage,
                BattlesFought = d.BattlesFought
            })
            .ToList();

        // ============= Team records =============
        var teamRecords =
            from p in parties
            let played = battles.Where(b => b.PartyAId == p.Id || b.PartyBId == p.Id).ToList()
            where played.Count > 0
            let wins = played.Count(b =>
                (b.PartyAId == p.Id && b.Outcome == BattleOutcome.TeamAWon) ||
                (b.PartyBId == p.Id && b.Outcome == BattleOutcome.TeamBWon))
            let draws = played.Count(b => b.Outcome == BattleOutcome.Draw)
            orderby wins descending
            select new TeamRecord
            {
                TeamName = p.Name,
                Wins = wins,
                Draws = draws,
                Losses = played.Count - wins - draws
            };

        stats.Teams = teamRecords.ToList();

        return stats;
    }
}