using RpgApp.Shared.Exceptions;
using RpgApp.Shared.Game;
namespace RpgApp.Shared.Models;

public abstract partial class Character
{
    public abstract int CalculateDamage(Dice dice, bool isCritical);

    public virtual void TakeDamage(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Damage cannot be negative.");

        CurrentHp = Math.Max(0, CurrentHp - amount);
    }

    public void Heal(int amount)
    {
        if (!IsAlive || amount <= 0)
            return;

        CurrentHp = Math.Min(MaxHp, CurrentHp + amount);
    }

    public virtual void RestoreToFull()
    {
        CurrentHp = MaxHp;
    }

    public bool IsCriticalHit(int attackRoll)
    {
        return attackRoll >= CritThreshold;
    }
}