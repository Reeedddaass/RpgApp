namespace RpgApp.Shared.Exceptions;

public class NotEnoughManaException : GameException
{
    public NotEnoughManaException(int required, int available) : base(
        $"Not enough mana. Required: {required}, available: {available}.")
    {
        Required = required;
        Available = available;
    }

    public int Required { get; }
    public int Available { get; }
}