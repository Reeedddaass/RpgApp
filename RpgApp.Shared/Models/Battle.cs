using RpgApp.Shared.Enums;

namespace RpgApp.Shared.Models;

public class Battle
{
    public Battle()
    {
        Date = DateTime.UtcNow;
    }

    public Battle(Party partyA, Party partyB, int seed) : this()
    {
        PartyA = partyA;
        PartyB = partyB;
        Seed = seed;
    }

    public int Id { get; set; }
    public DateTime Date { get; set; }
    public int Seed { get; set; }

    public int PartyAId { get; set; }
    public Party? PartyA { get; set; }

    public int PartyBId { get; set; }
    public Party? PartyB { get; set; }

    public BattleOutcome Outcome { get; set; }

    public List<BattleRound> Rounds { get; set; } = new();

    public int TotalDamage => Rounds.Sum(round => round.Damage);
    public int CriticalHitCount => Rounds.Count(round => round.IsCritical);
    public int RoundCount => Rounds.Count;

    public void AddRound(BattleRound round)
    {
        round.RoundNumber = RoundCount + 1;
        Rounds.Add(round);
    }
}