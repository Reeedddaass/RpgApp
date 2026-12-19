using RpgApp.Shared.Enums;
using RpgApp.Shared.Exceptions;
using RpgApp.Shared.Game;
using System.Text.Json.Serialization;

namespace RpgApp.Shared.Models;

public class Mage : Character
{
    public const int SpellCost = 10;
    public const int StaffDie = 4;

    [JsonInclude]
    public int Mana { get; private set; }

    public int MaxMana => 20 + EffectiveIntelligence * 5;

    public Mage(){ }
    public Mage(string name, Race race) : base(name, race) { Mana = MaxMana; }
    public Mage(string name, Race race, int level) : base(name, race, level) { Mana = MaxMana; }

    public override string ClassName => "Mage";
    public override int DamageDie => 8;
    public override int AttackBonus => GetModifier(EffectiveIntelligence);
    public void SpendMana(int amount)
    {
        if(amount > Mana)
        {
            throw new NotEnoughManaException(amount, Mana);
        }
        else
        {
            Mana -= amount;
        }
    }

    public override int CalculateDamage(Dice dice, bool isCritical)
    {
        try
        {
            SpendMana(SpellCost);
            int roll = 0;
            
            if (isCritical) { roll += dice.Roll(DamageDie) + dice.Roll(DamageDie); }
            else { roll += dice.Roll(DamageDie); }
            
            return Math.Max(1, roll + AttackBonus * 2);
        }
        catch (NotEnoughManaException)
        {
            int roll = 0;
            
            if (isCritical) { roll += dice.Roll(StaffDie) + dice.Roll(StaffDie); }
            else { roll += dice.Roll(StaffDie); }
            
            return Math.Max(1, roll + GetModifier(EffectiveStrength));
        }
    }

    public override void RestoreToFull()
    {
        base.RestoreToFull();
        Mana = MaxMana;
    }
    
    protected override (int Str, int Dex, int Int, int Con) GetClassBonus() => (0, 1, 2, 0);
}