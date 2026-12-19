using System.Net;
using System.Net.Http.Json;
using RpgApp.Shared.Models;

namespace RpgApp.Client.Services;

public class GameApiClient
{
    private readonly HttpClient _http;

    public GameApiClient(HttpClient http)
    {
        _http = http;
    }

    // ============= Characters =============

    // GET api/characters
    public async Task<List<Character>> GetCharactersAsync()
    {
        return await _http.GetFromJsonAsync<List<Character>>("api/characters") ?? new List<Character>();
    }

    // GET api/characters/#
    public async Task<Character?> GetCharacterAsync(int id)
    {
        HttpResponseMessage response = await _http.GetAsync($"api/characters/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<Character>();
    }

    // POST api/characters
    public async Task<Character> CreateCharacterAsync(Character character)
    {
        await EnsureAntiforgeryTokenAsync();
        HttpResponseMessage response = await _http.PostAsJsonAsync<Character>("api/characters", character);
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<Character>())!;
    }

    // PUT api/characters/#
    public async Task UpdateCharacterAsync(Character character)
    {
        await EnsureAntiforgeryTokenAsync();
        HttpResponseMessage response = await _http.PutAsJsonAsync<Character>($"api/characters/{character.Id}", character);
        await EnsureSuccessAsync(response);
    }

    // DELETE api/characters/#
    public async Task DeleteCharacterAsync(int id)
    {
        await EnsureAntiforgeryTokenAsync();
        HttpResponseMessage response = await _http.DeleteAsync($"api/characters/{id}");
        await EnsureSuccessAsync(response);
    }

    // ============= Parties =============

    // GET api/parties
    public async Task<List<Party>> GetPartiesAsync()
    {
        return await _http.GetFromJsonAsync<List<Party>>("api/parties") ?? new List<Party>();
    }

    // GET api/parties/#
    public async Task<Party?> GetPartyAsync(int id)
    {
        HttpResponseMessage response = await _http.GetAsync($"api/parties/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<Party>();
    }

    // POST api/parties
    public async Task<Party> CreatePartyAsync(Party party)
    {
        await EnsureAntiforgeryTokenAsync();
        HttpResponseMessage response = await _http.PostAsJsonAsync("api/parties", party);
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<Party>())!;
    }

    // PUT api/parties/#
    public async Task UpdatePartyAsync(Party party)
    {
        await EnsureAntiforgeryTokenAsync();
        HttpResponseMessage response = await _http.PutAsJsonAsync($"api/parties/{party.Id}", party);
        await EnsureSuccessAsync(response);
    }

    // DELETE api/parties/#
    public async Task DeletePartyAsync(int id)
    {
        await EnsureAntiforgeryTokenAsync();
        HttpResponseMessage response = await _http.DeleteAsync($"api/parties/{id}");
        await EnsureSuccessAsync(response);
    }

    // POST api/parties/#/members/#
    public async Task AddMemberAsync(int partyId, int characterId)
    {
        await EnsureAntiforgeryTokenAsync();
        HttpResponseMessage response = await _http.PostAsync($"api/parties/{partyId}/members/{characterId}", null);
        await EnsureSuccessAsync(response);
    }

    // DELETE api/parties/#/members/#
    public async Task RemoveMemberAsync(int partyId, int characterId)
    {
        await EnsureAntiforgeryTokenAsync();
        HttpResponseMessage response = await _http.DeleteAsync($"api/parties/{partyId}/members/{characterId}");
        await EnsureSuccessAsync(response);
    }

    // ============= Battles =============

    // GET api/battles
    public async Task<List<Battle>> GetBattlesAsync()
    {
        return await _http.GetFromJsonAsync<List<Battle>>("api/battles") ?? new List<Battle>();
    }

    // GET api/battles/#
    public async Task<Battle?> GetBattleAsync(int id)
    {
        HttpResponseMessage response = await _http.GetAsync($"api/battles/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<Battle>();
    }
    
    // GET api/stats
    public async Task<BattleStats> GetStatsAsync()
    {
        return await _http.GetFromJsonAsync<BattleStats>("api/stats") ?? new BattleStats();
    }

    // POST api/battles
    public async Task<Battle> StartBattleAsync(int partyAId, int partyBId)
    {
        await EnsureAntiforgeryTokenAsync();
        var request = new StartBattleRequest
        {
            PartyAId = partyAId,
            PartyBId = partyBId
        };

        HttpResponseMessage response = await _http.PostAsJsonAsync("api/battles", request);
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<Battle>())!;
    }

    // DELETE api/battles/#
    public async Task DeleteBattleAsync(int id)
    {
        await EnsureAntiforgeryTokenAsync();
        HttpResponseMessage response = await _http.DeleteAsync($"api/battles/{id}");
        await EnsureSuccessAsync(response);
    }

    // ==================== Helpers ====================

    private bool _antiforgeryReady;

    private async Task EnsureAntiforgeryTokenAsync()
    {
        if (_antiforgeryReady)
            return;

        string token = await _http.GetStringAsync("api/antiforgery/token");
        _http.DefaultRequestHeaders.Remove("RequestVerificationToken");
        _http.DefaultRequestHeaders.Add("RequestVerificationToken", token);
        _antiforgeryReady = true;
    }
    
    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
            return;

        string message = await response.Content.ReadAsStringAsync();
        throw new ApiException((int)response.StatusCode, message);
    }
}