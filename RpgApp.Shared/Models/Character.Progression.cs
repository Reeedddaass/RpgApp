using RpgApp.Shared.Enums;
using RpgApp.Shared.Exceptions;

namespace RpgApp.Shared.Models;

public abstract partial class Character
{
    public int GetBaseStat(Stat stat)
    {
        return stat switch
        {
            Stat.Strength => Strength,
            Stat.Intelligence => Intelligence,
            Stat.Dexterity => Dexterity,
            Stat.Constitution => Constitution,
            _ => throw new ArgumentOutOfRangeException(nameof(stat))
        };
    }

    public int GetEffectiveStat(Stat stat)
    {
        return stat switch
        {
            Stat.Strength => EffectiveStrength,
            Stat.Intelligence => EffectiveIntelligence,
            Stat.Dexterity => EffectiveDexterity,
            Stat.Constitution => EffectiveConstitution,
            _ => throw new ArgumentOutOfRangeException(nameof(stat))
        };
    }

    private void SetBaseStat(Stat stat, int value)
    {
        switch (stat)
        {
            case Stat.Strength: Strength = value; break;
            case Stat.Dexterity: Dexterity = value; break;
            case Stat.Intelligence: Intelligence = value; break;
            case Stat.Constitution: Constitution = value; break;
        }
    }

    public void LevelUp()
    {
        if (Level >= MaxLevel)
            throw new InvalidLevelException(Level + 1, MinLevel, MaxLevel);

        Level++;
        UnspentPoints += PointsPerLevel;
        RestoreToFull();
    }
    
    public void LevelDown()
    {
        if (Level <= MinLevel)
            throw new InvalidLevelException(Level - 1, MinLevel, MaxLevel);

        if (UnspentPoints < PointsPerLevel)
            throw new GameException("Refund some stat points before lowering the level.");

        Level--;
        UnspentPoints -= PointsPerLevel;
        RestoreToFull();
    }

    public void SpendPoint(Stat stat)
    {
        if (UnspentPoints <= 0)
            throw new GameException("No unspent points available");

        var statValue = GetBaseStat(stat);
        if (statValue >= MaxStat)
            throw new GameException($"{stat} is already at maximum.");

        SetBaseStat(stat, ++statValue);
        UnspentPoints--;
        RestoreToFull();
    }

    public void RefundPoint(Stat stat)
    {
        var statValue = GetBaseStat(stat);
        if (statValue <= BaseStat)
            throw new GameException($"{stat} cannot go below {BaseStat}");

        SetBaseStat(stat, --statValue);
        UnspentPoints++;
        RestoreToFull();
    }

    public void ValidatePointAllocation()
    {
        if (Strength < BaseStat || Strength > MaxStat ||
            Dexterity < BaseStat || Dexterity > MaxStat ||
            Intelligence < BaseStat || Intelligence > MaxStat ||
            Constitution < BaseStat || Constitution > MaxStat)
            throw new GameException("Stats must be between 10 and 20.");

        var spent = Strength - BaseStat + (Dexterity - BaseStat) + (Intelligence - BaseStat) +
                    (Constitution - BaseStat);
        var expected = (Level - 1) * PointsPerLevel;

        if (spent + UnspentPoints != expected)
            throw new GameException(
                $"Invalid stat points: level {Level} gives {expected} points, but {spent + UnspentPoints} were used.");
        if (UnspentPoints < 0) throw new GameException("Unspent points cannot be negative.");
    }
}