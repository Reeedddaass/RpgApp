using RpgApp.Shared.Enums;
using RpgApp.Shared.Exceptions;
using RpgApp.Shared.Interfaces;
using RpgApp.Shared.Models;

namespace RpgApp.Shared.Game;

public class BattleSimulator : IBattleSimulator
{
    public const int MaxTurns = 50;

    public Battle Simulate(Party partyA, Party partyB, int seed)
    {
        if (partyA.Members.Count == 0 || partyB.Members.Count == 0)
            throw new GameException("Both parties must have at least one member");

        // ============= Preparation =============
        var dice = new Dice(seed);
        var battle = new Battle(partyA, partyB, seed);

        foreach (var character in partyA.Members) character.RestoreToFull();

        foreach (var character in partyB.Members) character.RestoreToFull();

        var turnOrder = RollInitiative(partyA, partyB, dice);

        // ============= Battle loop =============
        var turn = 0;

        while (turn < MaxTurns && partyA.HasAliveMembers && partyB.HasAliveMembers)
        {
            turn++;

            foreach (var attacker in turnOrder)
            {
                if (!attacker.IsAlive) continue;

                var enemyParty = partyA.Members.Contains(attacker) ? partyB : partyA;

                var aliveEnemies = enemyParty.Members.Where(character => character.IsAlive).ToList();

                if (aliveEnemies.Count == 0) break;

                var target = aliveEnemies.Count == 1
                    ? aliveEnemies[0]
                    : aliveEnemies[dice.Roll(aliveEnemies.Count) - 1];

                var round = ResolveAttack(attacker, target, dice);
                battle.AddRound(round);
            }
        }

        if (partyA.HasAliveMembers && !partyB.HasAliveMembers)
            battle.Outcome = BattleOutcome.TeamAWon;
        else if (!partyA.HasAliveMembers && partyB.HasAliveMembers)
            battle.Outcome = BattleOutcome.TeamBWon;
        else
            battle.Outcome = BattleOutcome.Draw;

        return battle;
    }

    private List<Character> RollInitiative(Party partyA, Party partyB, Dice dice)
    {
        return partyA.Members
            .Concat(partyB.Members)
            .OrderByDescending(c => dice.RollD20() + Character.GetModifier(c.EffectiveDexterity))
            .ToList();
    }

    private BattleRound ResolveAttack(Character attacker, Character target, Dice dice)
    {
        var roll = dice.RollD20();
        var total = roll + attacker.AttackBonus;
        var isCritical = attacker.IsCriticalHit(roll);
        var isHit = roll != 1 && (isCritical || total >= target.Defense);

        var hpBefore = target.CurrentHp;
        if (isHit)
        {
            var damage = attacker.CalculateDamage(dice, isCritical);
            target.TakeDamage(damage);
        }

        return new BattleRound
        {
            AttackerName = attacker.Name,
            AttackerClass = attacker.ClassName,
            TargetName = target.Name,
            AttackRoll = roll,
            AttackTotal = total,
            TargetDefense = target.Defense,
            IsHit = isHit,
            IsCritical = isCritical,
            Damage = hpBefore - target.CurrentHp,
            TargetHpAfter = target.CurrentHp,
            AttackerId = attacker.Id,
            TargetId = target.Id
        };
    }
}