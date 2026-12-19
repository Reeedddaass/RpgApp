namespace RpgApp.Shared.Exceptions;

public class GameException : Exception
{
    public GameException(string message) : base(message)
    {
    }
}