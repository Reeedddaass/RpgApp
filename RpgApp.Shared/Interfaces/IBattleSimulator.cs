using RpgApp.Shared.Models;

namespace RpgApp.Shared.Interfaces;

public interface IBattleSimulator
{
    Battle Simulate(Party partyA, Party partyB, int seed);
}