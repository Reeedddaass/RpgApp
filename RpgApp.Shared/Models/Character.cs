using System.ComponentModel.DataAnnotations;
using RpgApp.Shared.Enums;
using RpgApp.Shared.Interfaces;
using System.Text.Json.Serialization;

namespace RpgApp.Shared.Models;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(Warrior), "Warrior")]
[JsonDerivedType(typeof(Mage), "Mage")]
[JsonDerivedType(typeof(Rogue), "Rogue")]
public abstract partial class Character : IDamageable
{
    // ============= Constants =============
    public const int MinLevel = 1;
    public const int MaxLevel = 12;
    public const int BaseStat = 10;
    public const int MaxStat = 20;
    public const int PointsPerLevel = 1;

    // ============= Basic info =============
    public int Id { get; set; }
    public int? PartyId { get; set; }
    
    [JsonIgnore]
    public Party? Party { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "Name must be 2-30 characters long.")]
    public string Name { get; set; } = string.Empty;

    public Race Race { get; set; }

    [Range(typeof(decimal), "0", "1000000", ErrorMessage = "Gold must be between 0 and 1,000,000.")]
    public decimal Gold { get; set; }

    public DateTime CreatedAt { get; set; }

    // ============= Level =============
    private int _level = MinLevel;

    public int Level
    {
        get => _level;
        set => _level = Math.Clamp(value, MinLevel, MaxLevel);
    }

    // ============= Base stats =============
    [JsonInclude]
    [Range(BaseStat, MaxStat, ErrorMessage = "Strength must be between 1 and 20.")]
    public int Strength { get; set; } = BaseStat;

    [JsonInclude]
    [Range(BaseStat, MaxStat, ErrorMessage = "Dexterity must be between 1 and 20.")]
    public int Dexterity { get; set; } = BaseStat;

    [JsonInclude]
    [Range(BaseStat, MaxStat, ErrorMessage = "Intelligence must be between 1 and 20.")]
    public int Intelligence { get; set; } = BaseStat;

    [JsonInclude]
    [Range(BaseStat, MaxStat, ErrorMessage = "Constitution must be between 1 and 20.")]
    public int Constitution { get; set; } = BaseStat;

    // ============= Health =============
    [JsonInclude]
    public int CurrentHp { get; private set; }
    
    [JsonInclude]
    public int UnspentPoints { get; private set; }

    // ============= Calculated values =============
    public int EffectiveStrength => Strength + GetRaceBonus().Str + GetClassBonus().Str;
    public int EffectiveDexterity => Dexterity + GetRaceBonus().Dex + GetClassBonus().Dex;
    public int EffectiveIntelligence => Intelligence + GetRaceBonus().Int + GetClassBonus().Int;
    public int EffectiveConstitution => Constitution + GetRaceBonus().Con + GetClassBonus().Con;

    public int MaxHp => 30 + EffectiveConstitution * 5 + Level * 5;
    public bool IsAlive => CurrentHp > 0;

    public abstract string ClassName { get; }
    
    // ============= Dice rules =============
    public static int GetModifier(int stat)
    {
        double halfRounded = Math.Floor((stat - 10) / 2.0);
        return (int)halfRounded;
    }
    
    public abstract int DamageDie { get; }
    public abstract int AttackBonus { get; }
    public virtual int CritThreshold => 20;
    public virtual int Defense => 10 + GetModifier(EffectiveDexterity);

    // ============= Constructors =============
    protected Character()
    {
        CreatedAt = DateTime.UtcNow;
    }

    protected Character(string name, Race race) : this()
    {
        Name = name;
        Race = race;
        CurrentHp = MaxHp;
    }

    protected Character(string name, Race race, int level) : this(name, race)
    {
        Level = level;
        UnspentPoints = (Level - 1) * PointsPerLevel;
        CurrentHp = MaxHp;
    }

    // ============= Bonuses =============
    private (int Str, int Dex, int Int, int Con) GetRaceBonus() => Race switch
    {
        Race.Human    => (1, 1, 1, 1),
        Race.Elf      => (0, 2, 1, -1),
        Race.Dwarf    => (1, -1, 0, 2),
        Race.Orc      => (3, 0, -1, 0),
        Race.Halfling => (-1, 2, 0, 1),
        _             => (0, 0, 0, 0)
    };
    
    protected abstract (int Str, int Dex, int Int, int Con) GetClassBonus();
}