namespace RpgApp.Shared.Models;

public class BattleRound
{
    public int Id { get; set; }

    public int BattleId { get; set; }
    public int RoundNumber { get; set; }

    public string AttackerName { get; set; } = string.Empty;
    public string AttackerClass { get; set; } = string.Empty;
    public string TargetName { get; set; } = string.Empty;
    public int AttackerId { get; set; }
    public int TargetId { get; set; }

    public int AttackRoll { get; set; }
    public int AttackTotal { get; set; }
    public int TargetDefense { get; set; }
    public bool IsHit { get; set; }
    public bool IsCritical { get; set; }
    public int Damage { get; set; }
    public int TargetHpAfter { get; set; }

    public string GetDescription()
    {
        int bonus = AttackTotal - AttackRoll;
        string bonusText = bonus >= 0 ? $"+ {bonus}" : $"- {Math.Abs(bonus)}";

        string start = $"{AttackerName} rolls {AttackRoll} {bonusText} = {AttackTotal} vs Defense {TargetDefense} - ";
        string damagePart = $"{Damage} damage to {TargetName} ({TargetHpAfter} HP left)";

        if (!IsHit) { return start + "MISS!"; }
        if (IsCritical) { return start + "CRITICAL HIT! " + damagePart; }

        return start + "HIT! " + damagePart;
    }
}