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

        foreach (var character in partyA.Members)
        {
            character.RestoreToFull();
        }

        foreach (var character in partyB.Members)
        {
            character.RestoreToFull();
        }

        List<Character> turnOrder = RollInitiative(partyA, partyB, dice);

        // ============= Battle loop =============
        int turn = 0;

        while (turn < MaxTurns && partyA.HasAliveMembers && partyB.HasAliveMembers)
        {
            turn++;

            foreach (var attacker in turnOrder)
            {
                if (!attacker.IsAlive) continue;

                Party enemyParty = partyA.Members.Contains(attacker) ? partyB : partyA;

                List<Character> aliveEnemies = enemyParty.Members.Where(character => character.IsAlive).ToList();

                if (aliveEnemies.Count == 0) break;

                Character target = aliveEnemies.Count == 1
                    ? aliveEnemies[0]
                    : aliveEnemies[dice.Roll(aliveEnemies.Count) - 1];

                BattleRound round = ResolveAttack(attacker, target, dice);
                battle.AddRound(round);
            }
        }
        
        if (partyA.HasAliveMembers && !partyB.HasAliveMembers) { battle.Outcome = BattleOutcome.TeamAWon; }
        else if (!partyA.HasAliveMembers && partyB.HasAliveMembers) { battle.Outcome = BattleOutcome.TeamBWon; }
        else { battle.Outcome = BattleOutcome.Draw; }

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
        int roll = dice.RollD20();
        int total = roll + attacker.AttackBonus;
        bool isCritical = attacker.IsCriticalHit(roll);
        bool isHit = roll != 1 && (isCritical || total >= target.Defense);

        int hpBefore = target.CurrentHp;
        if (isHit)
        {
            int damage = attacker.CalculateDamage(dice, isCritical);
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
            AttackerId =  attacker.Id,
            TargetId =  target.Id,
        };
    }
}