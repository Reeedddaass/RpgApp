namespace RpgApp.Shared.Exceptions;

public class InvalidLevelException : GameException
{
    public int AttemptedLevel { get; }

    public InvalidLevelException(int attemptedLevel, int minLevel, int maxLevel) : base(
        $"Level {attemptedLevel} is invalid. Level must be between {minLevel} and {maxLevel}.")
    {
        AttemptedLevel = attemptedLevel;
    }

}