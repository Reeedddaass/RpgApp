using System.ComponentModel.DataAnnotations;
using RpgApp.Shared.Enums;
using RpgApp.Shared.Game;

namespace RpgApp.Shared.Models;

public class Warrior : Character
{
    [Range(0, 10, ErrorMessage = "Armor rating must be between 0 and 10.")]
    public int ArmorRating { get; set; } = 2;

    public Warrior() { }
    public Warrior(string name, Race race) : base(name, race) { }
    public Warrior(string name, Race race, int level, int armorRating) : base(name, race, level) { ArmorRating = armorRating; }

    public override string ClassName => "Warrior";
    public override int DamageDie => 10;
    public override int AttackBonus => GetModifier(EffectiveStrength);
    
    public override int CalculateDamage(Dice dice, bool isCritical)
    {
        int roll = 0;
        
        if (isCritical) { roll += dice.Roll(2, DamageDie); }
        else { roll += dice.Roll(DamageDie); }
        
        return Math.Max(1, roll + AttackBonus);
    }

    public override void TakeDamage(int amount)
    {
        int reducedDamage = Math.Max(1, amount - ArmorRating);
        base.TakeDamage(reducedDamage);
    }

    protected override (int Str, int Dex, int Int, int Con) GetClassBonus() => (2, 0, 0, 1);
}