namespace RpgApp.Shared.Game;

public class Dice
{
    private readonly Random _random;

    public Dice()
    {
        _random = new Random();
    }

    public Dice(int seed)
    {
        _random = new Random(seed);
    }

    public int Roll(int sides)
    {
        if (sides < 2) throw new ArgumentOutOfRangeException(nameof(sides), "Dice must have at least 2 sides");
        return _random.Next(1, sides + 1);
    }

    public int Roll(int count, int sides)
    {
        if (count < 1) throw new ArgumentOutOfRangeException(nameof(count), "Must be greater than 0 rolls");
        var total = 0;
        for (var i = 0; i < count; i++) total += Roll(sides);
        return total;
    }

    public int RollD20()
    {
        return Roll(20);
    }
}