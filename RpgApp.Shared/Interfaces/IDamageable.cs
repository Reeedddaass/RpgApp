namespace RpgApp.Shared.Interfaces;

public interface IDamageable
{
    int CurrentHp { get; }
    bool IsAlive { get; }
    
    void TakeDamage(int amount);
}