using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using BlazorPokeApi.Models;

namespace BlazorPokeApi.Services
{
    public class PokemonService
    {
        private readonly HttpClient _http;

        public PokemonService(HttpClient http)
        {
            _http = http;
        }

        public async Task<Pokemon?> GetPokemonByNameAsync(string name)
        {
            try
            {
                var pokemon = await _http.GetFromJsonAsync<Pokemon>($"https://pokeapi.co/api/v2/pokemon/{name.ToLower()}");
                return pokemon;
            }
            catch
            {
                return null;
            }
        }
    }
}