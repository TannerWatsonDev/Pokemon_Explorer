using System.Collections.Generic;
using System.Threading.Tasks;

namespace _09___PokemonExplorer
{
    public interface IPokemonApiService
    {
        Task<int> GetPokemonCountAsync();
        Task<Pokemon> GetPokemonAsync(int pokemonId);
        Task<Pokemon> GetPokemonByNameAsync(string name);
        Task<PokemonSpecies> GetPokemonSpeciesAsync(int pokemonId);
        Task<EvolutionChain> GetEvolutionChainAsync(string url);
    }
}