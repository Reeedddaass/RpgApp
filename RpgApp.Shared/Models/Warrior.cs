using System.ComponentModel.DataAnnotations;
using RpgApp.Shared.Enums;
using RpgApp.Shared.Game;

namespace RpgApp.Shared.Models;

public class Warrior : Character
{
    public Warrior()
    {
    }

    public Warrior(string name, Race race) : base(name, race)
    {
    }

    public Warrior(string name, Race race, int level, int armorRating) : base(name, race, level)
    {
        ArmorRating = armorRating;
    }

    [Range(0, 10, ErrorMessage = "Armor rating must be between 0 and 10.")]
    public int ArmorRating { get; set; } = 2;

    public override string ClassName => "Warrior";
    public override int DamageDie => 10;
    public override int AttackBonus => GetModifier(EffectiveStrength) + ProficiencyBonus;

    public override int CalculateDamage(Dice dice, bool isCritical)
    {
        var roll = 0;

        if (isCritical)
            roll += DamageDie + dice.Roll(DamageDie);
        else
            roll += dice.Roll(DamageDie);

        return Math.Max(1, roll + GetModifier(EffectiveStrength) + LevelDamageBonus);
    }

    public override void TakeDamage(int amount)
    {
        var reducedDamage = Math.Max(1, amount - ArmorRating / 2);
        base.TakeDamage(reducedDamage);
    }

    protected override (int Str, int Dex, int Int, int Con) GetClassBonus()
    {
        return (2, 0, 0, 1);
    }
}