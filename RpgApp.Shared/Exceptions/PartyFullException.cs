namespace RpgApp.Shared.Exceptions;

public class PartyFullException : GameException
{
    public string PartyName { get; }

    public PartyFullException(string partyName, int maxSize) : base(
        $"Party '{partyName}' is full. Maximum size is {maxSize} members.")
    {
        PartyName = partyName;
    }
}