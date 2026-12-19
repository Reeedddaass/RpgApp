namespace RpgApp.Shared.Exceptions;

public class InvalidLevelException : GameException
{
    public InvalidLevelException(int attemptedLevel, int minLevel, int maxLevel) : base(
        $"Level {attemptedLevel} is invalid. Level must be between {minLevel} and {maxLevel}.")
    {
        AttemptedLevel = attemptedLevel;
    }

    public int AttemptedLevel { get; }
}