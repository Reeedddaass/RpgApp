namespace RpgApp.Shared.Models;

public class BattleStats
{
    public int TotalBattles { get; set; }
    public int TotalAttacks { get; set; }
    public double AverageAttacksPerBattle { get; set; }
    public int HighestHit { get; set; }

    public List<ClassStats> Classes { get; set; } = new();
    public List<DamageDealer> TopDamageDealers { get; set; } = new();
    public List<TeamRecord> Teams { get; set; } = new();
}

public class ClassStats
{
    public string ClassName { get; set; } = string.Empty;
    public int Attacks { get; set; }
    public double HitRate { get; set; }
    public int CriticalHits { get; set; }
    public int TotalDamage { get; set; }
}

public class DamageDealer
{
    public string Name { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public int TotalDamage { get; set; }
    public int BattlesFought { get; set; }
}

public class TeamRecord
{
    public string TeamName { get; set; } = string.Empty;
    public int Wins { get; set; }
    public int Draws { get; set; }
    public int Losses { get; set; }
}