using System.ComponentModel.DataAnnotations;
using RpgApp.Shared.Exceptions;

namespace RpgApp.Shared.Models;

public class Party
{
    public const int MaxSize = 4;

    public Party()
    {
    }

    public Party(string name)
    {
        Name = name;
    }

    public Party(string name, string? description) : this(name)
    {
        Description = description;
    }

    public int Id { get; set; }

    [Required(ErrorMessage = "Party name is required.")]
    [StringLength(40, MinimumLength = 2, ErrorMessage = "Party name must be 2-40 characters long.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(200)] public string? Description { get; set; }

    public List<Character> Members { get; set; } = new();

    public bool IsFull => Members.Count >= MaxSize;
    public bool HasAliveMembers => Members.Any(character => character.IsAlive);

    public void AddMember(Character character)
    {
        if (IsFull) throw new PartyFullException(Name, MaxSize);

        if (Members.Contains(character)) throw new GameException($"{character.Name} is already in this party.");

        Members.Add(character);
    }

    public bool RemoveMember(Character character)
    {
        return Members.Remove(character);
    }

    public int GetTotalLevel()
    {
        return Members.Sum(character => character.Level);
    }

    public double GetAverageLevel()
    {
        if (Members.Count == 0) return 0;
        return Members.Average(character => character.Level);
    }
}