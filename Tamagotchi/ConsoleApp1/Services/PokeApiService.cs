using RestSharp;
using System.Text.Json;
using ConsoleApp1.Models; 

namespace ConsoleApp1.Services;

public class PokeApiService
{
    private readonly RestClient _client;

    public PokeApiService()
    {
        _client = new RestClient("https://pokeapi.co/api/v2/");
    }

    public async Task<Mascote?> ObterDetalhesDoMascote(string nomeEspecie)
    {
        var request = new RestRequest($"pokemon/{nomeEspecie.ToLower()}", Method.Get);
        var response = await _client.ExecuteAsync(request);

        if (response.IsSuccessStatusCode && response.Content != null)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var api = JsonSerializer.Deserialize<PokemonApiResponse>(response.Content, options);
            
            if (api == null) return null;

            var mascote = new Mascote
            {
                Name = api.Name,

                Tipos = api.Types?
                    .Select(t => t.Type.Name)
                    .ToList() ?? new List<string>(),

                Habilidades = api.Abilities?
                    .Select(a => a.Ability.Name)
                    .ToList() ?? new List<string>()
            };

            return mascote;
        }
        return null;
    }
}