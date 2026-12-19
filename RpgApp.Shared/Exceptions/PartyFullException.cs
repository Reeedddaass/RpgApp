namespace RpgApp.Shared.Exceptions;

public class PartyFullException : GameException
{
    public PartyFullException(string partyName, int maxSize) : base(
        $"Party '{partyName}' is full. Maximum size is {maxSize} members.")
    {
        PartyName = partyName;
    }

    public string PartyName { get; }
}