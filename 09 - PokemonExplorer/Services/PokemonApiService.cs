using PokeApiNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _09___PokemonExplorer
{ 
    public class PokemonApiService : IPokemonApiService
    {
        // create private instance of PokeApiNet
        private PokeApiClient _pokeClient;

        // default constructor
        public PokemonApiService()
        {
            _pokeClient = new PokeApiClient();
        }

        // full constructor passing in PokeApiClient
        public PokemonApiService(PokeApiClient pokeApiClient)
        {
            // checks if pokeapiclient is null, if so...make a new instance
            if (pokeApiClient == null)
            {
                // if null set _pokeClient with a new instance
                _pokeClient = new PokeApiClient();
            }
            else
            {
                // set the argument = _pokeClient
                _pokeClient = pokeApiClient;
            }
        }

        // Async Method to Get the number of pokemon in pokeapi
        public async Task<int> GetPokemonCountAsync()
        {
            try
            {
                var pokemonCount = await _pokeClient.GetNamedResourcePageAsync<PokeApiNet.Pokemon>(1, 0);
                return pokemonCount.Count;
            }
            catch (Exception ex)
            {
                // 
                throw new Exception($"Error fetching Pokemon count: {ex.Message}", ex);
            }
        }

        // async method to get a Pokemon object when passing in an Id 
        public async Task<Pokemon> GetPokemonAsync(int pokemonId)
        {
            try
            {
                var selectedPokemon = await _pokeClient.GetResourceAsync<PokeApiNet.Pokemon>(pokemonId);

                var types = selectedPokemon.Types.Select(t => t.Type.Name).ToList();

                return new Pokemon(
                    selectedPokemon.Id,
                    selectedPokemon.Name,
                    selectedPokemon.Weight,
                    selectedPokemon.Height,
                    types
                );
            }
            // general exception message...sends its variable with it to provide more info
            catch (Exception ex)
            {
                
                throw new Exception($"Error fetching Pokemon data by ID: {ex.Message}", ex);
            }
        }

        // gets pokemon object when passing in a Name...used to access evolutionchain endpoint
        public async Task<Pokemon> GetPokemonByNameAsync(string name)
        {
            try
            {
                // gets pokemon object when passing in a Name...used to access evolutionchain endpoint
                var selectedPokemon = await _pokeClient.GetResourceAsync<PokeApiNet.Pokemon>(name.ToLower());

                // gets pokemon species using the GetPokemonSpeciesAsync method
                var pokemonSpecies = await GetPokemonSpeciesAsync(selectedPokemon.Id);
                // sets the evolutionchain url to a variable 
                var evolutionChainUrl = pokemonSpecies.EvolutionChainUrl;

                // variable used to store evolution chain data
                EvolutionChain evolutionChain;
                // check if evolutionChainUrl is null or empty, if so create blank list
                if (string.IsNullOrEmpty(evolutionChainUrl))
                {
                    evolutionChain = new EvolutionChain(new List<string>());
                }
                // if not null or empty, pass the url into the GetEvolutionChainAsync method
                else
                {
                    evolutionChain = await GetEvolutionChainAsync(evolutionChainUrl);
                }
                // sets a variable to store the type of the selectedPokemon object and adds it to the types list 
                var types = selectedPokemon.Types.Select(t => t.Type.Name).ToList();

                // returns pokemon object info:
                return new Pokemon(
                    selectedPokemon.Id,
                    selectedPokemon.Name,
                    selectedPokemon.Weight,
                    selectedPokemon.Height,
                    types,
                    evolutionChain
                );
            }
            // general exception message...sends its variable with it to provide more info
            catch (Exception ex)
            {
                throw new Exception($"Error fetching Pokemon data by name: {ex.Message}", ex);
            }
        }


        // gets pokemon objects species when passed an Id
        public async Task<PokemonSpecies> GetPokemonSpeciesAsync(int pokemonId)
        {
            try
            {
                // sets variable to store pokemonspecies from the GetResourceAsync request using pokeapinet namespace and pokemon species endpoint
                var pokemonSpecies = await _pokeClient.GetResourceAsync<PokeApiNet.PokemonSpecies>(pokemonId);
                // sets variable to store evolution chain url
                var evolutionChainUrl = pokemonSpecies.EvolutionChain.Url;
                // returns PokemonSpecies info:
                return new PokemonSpecies(
                    pokemonSpecies.Id,
                    pokemonSpecies.Name,
                    evolutionChainUrl
                );
            }
            // general exception message...sends its variable with it to provide more info
            catch (Exception ex)
            {
                throw new Exception($"Error fetching Pokemon species data: {ex.Message}", ex);
            }
        }

        // Method to get evolution chain of Pokemon object when passed the evolution chain URL
        public async Task<EvolutionChain> GetEvolutionChainAsync(string url)
        {
            try
            {
                // splits evolution chain URL into separate parts based on each "/". Extracts the Id out of the url
                var evolutionChainId = url.Split('/').Reverse().Skip(1).First();

                // gets the evolution chain resource using the extracted Id
                var pokemonEvolutionChain = await _pokeClient.GetResourceAsync<PokeApiNet.EvolutionChain>(int.Parse(evolutionChainId));

                // returns empty list if null
                if (pokemonEvolutionChain == null || pokemonEvolutionChain.Chain == null)
                {
                    return new EvolutionChain(new List<string>());
                }

                // adds all evolution names to a list
                var allEvolutions = new List<string>();
                CollectEvolutions(pokemonEvolutionChain.Chain, allEvolutions);

                return new EvolutionChain(allEvolutions);
            }
            // General exception message...sends its variable with it to provide more info
            catch (Exception ex)
            {
                throw new Exception($"Error fetching evolution chain data: {ex.Message}", ex);
            }
        }

        
        private void CollectEvolutions(PokeApiNet.ChainLink chain, List<string> allEvolutions)
        {
            // adds current pokemons species name to the list
            allEvolutions.Add(chain.Species.Name);

            // loops through each evolves to in the evolution chain
            foreach (var evolvesTo in chain.EvolvesTo)
            {
                CollectEvolutions(evolvesTo, allEvolutions);
            }
        }



    }// end of PokemonApiService Class
}// end of namespace