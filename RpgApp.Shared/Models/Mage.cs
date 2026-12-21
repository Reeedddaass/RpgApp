using System.Text.Json.Serialization;
using RpgApp.Shared.Enums;
using RpgApp.Shared.Exceptions;
using RpgApp.Shared.Game;

namespace RpgApp.Shared.Models;

public class Mage : Character
{
    public const int SpellCost = 10;
    public const int StaffDie = 4;

    public Mage()
    {
    }

    public Mage(string name, Race race) : base(name, race)
    {
        Mana = MaxMana;
    }

    public Mage(string name, Race race, int level) : base(name, race, level)
    {
        Mana = MaxMana;
    }

    [JsonInclude] public int Mana { get; private set; }

    public int MaxMana => 10 + EffectiveIntelligence * 2;

    public override string ClassName => "Mage";
    public override int DamageDie => 8;
    public override int AttackBonus => GetModifier(EffectiveIntelligence) + ProficiencyBonus;

    public void SpendMana(int amount)
    {
        if (amount > Mana) throw new NotEnoughManaException(amount, Mana);

        Mana -= amount;
    }

    public override int CalculateDamage(Dice dice, bool isCritical)
    {
        try
        {
            SpendMana(SpellCost);
            var roll = 0;

            if (isCritical)
                roll += DamageDie + dice.Roll(DamageDie);
            else
                roll += dice.Roll(DamageDie);

            return Math.Max(1, roll + GetModifier(EffectiveIntelligence) * 2 + LevelDamageBonus);
        }
        catch (NotEnoughManaException)
        {
            var roll = 0;

            if (isCritical)
                roll += dice.Roll(StaffDie) + dice.Roll(StaffDie);
            else
                roll += dice.Roll(StaffDie);

            return Math.Max(1, roll + GetModifier(EffectiveStrength));
        }
    }

    public override void RestoreToFull()
    {
        base.RestoreToFull();
        Mana = MaxMana;
    }

    protected override (int Str, int Dex, int Int, int Con) GetClassBonus()
    {
        return (0, 1, 2, 0);
    }
}