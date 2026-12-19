namespace RpgApp.Shared.Exceptions;

public class NotEnoughManaException : GameException
{
    public int Required { get; }
    public int Available { get; }

    public NotEnoughManaException(int required, int available) : base(
        $"Not enough mana. Required: {required}, available: {available}.")
    {
        Required = required;
        Available = available;
    }
}