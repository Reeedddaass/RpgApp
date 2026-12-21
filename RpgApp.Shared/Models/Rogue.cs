using RpgApp.Shared.Enums;
using RpgApp.Shared.Game;

namespace RpgApp.Shared.Models;

public class Rogue : Character
{
    public Rogue()
    {
    }

    public Rogue(string name, Race race) : base(name, race)
    {
    }

    public Rogue(string name, Race race, int level) : base(name, race, level)
    {
    }

    public override string ClassName => "Rogue";
    public override int DamageDie => 6;
    public override int AttackBonus => GetModifier(EffectiveDexterity) + ProficiencyBonus;
    public override int CritThreshold => 19;
    public override int Defense => base.Defense + 2;

    public override int CalculateDamage(Dice dice, bool isCritical)
    {
        var roll = 0;

        if (isCritical)
            roll += DamageDie + dice.Roll(2, DamageDie);
        else
            roll += dice.Roll(DamageDie);

        return Math.Max(1, roll + GetModifier(EffectiveDexterity) + LevelDamageBonus);
    }

    protected override (int Str, int Dex, int Int, int Con) GetClassBonus()
    {
        return (0, 2, 1, 0);
    }
}