using System.ComponentModel.DataAnnotations;

namespace RpgApp.Shared.Models;

public class StartBattleRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Choose the first party")]
    public int PartyAId { get; set; }
    
    [Range(1, int.MaxValue, ErrorMessage = "Choose the second party")]
    public int PartyBId { get; set; }
}