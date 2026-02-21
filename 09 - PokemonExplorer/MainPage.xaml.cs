using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Navigation;

namespace _09___PokemonExplorer
{
    public sealed partial class MainPage : Page, IMainPage
    {
        // creat private variable for PokemonApiNet using its interface for testing purposes
        private readonly IPokemonApiService _pokemonApiService;

        // public variable to store Pokemon object for this page if needed
        public Pokemon SelectedPokemon { get; set; }

        // default constructor for xaml
        public MainPage()
        {
            // new instance of PokeApiService
            _pokemonApiService = new PokemonApiService();
            InitializeComponent();
        }

        // constructor with dependency injection...made for testing purposes
        public MainPage(IPokemonApiService pokemonApiService)
        {
            if (pokemonApiService == null)
            {
                throw new ArgumentNullException(nameof(pokemonApiService), "PokemonApiService cannot be null.");
            }
            _pokemonApiService = pokemonApiService;
            InitializeComponent();
        }

        // method to set what happens when the page is navigated to from another page
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            HandleNavigation(e);
        }

        // public method to handle the navigation for interfacing/testing purposes.
        public void HandleNavigation(NavigationEventArgs e)
        {
            // if passed parameter is a Pokemon object, then set it equal to SelectedPokemon object variable
            if (e.Parameter is Pokemon pokemon)
            {
                SelectedPokemon = pokemon;
                UpdatePokemonInfoTextBlock(SelectedPokemon.ToString());
            }
        }

        // RANDOM BUTTON CLICK METHODS
        private async void RandomPokemonButton_Click(object sender, RoutedEventArgs e)
        {
            await RandomPokemonButton_ClickAsync();
        }

        // async method for random button click to generate a random Id in order to get a random pokemon object
        public async Task RandomPokemonButton_ClickAsync()
        {
            try
            {
                // checks the amount of pokemon objects available in PokeApi
                int pokemonCount = await _pokemonApiService.GetPokemonCountAsync();
                // setting new instance of Random class to pick random pokemon
                Random random = new Random();
                // saves a random number to randomID using pokemonCount as the max range for number generation.
                int randomId = random.Next(1, pokemonCount + 1);

                // set variable to store information from a PokeApiNet request to get a Pokemon Object when passed an Id number
                var pokemon = await _pokemonApiService.GetPokemonAsync(randomId);

                // set up new Pokemon Object using the info from GetPokemonAsync
                    SelectedPokemon = new Pokemon(
                    pokemon.Id,
                    pokemon.Name,
                    pokemon.Weight,
                    pokemon.Height,
                    pokemon.Types
                );
                // displays pokemons basic info in the TextBlock using Pokemon.cs ToString Override.
                UpdatePokemonInfoTextBlock(SelectedPokemon.ToString());
            }
            // catch for httprequest exceptions
            catch (HttpRequestException ex)
            {
                UpdatePokemonInfoTextBlock($"Network error: {ex.Message}");
            }
            // generalized exceptions
            catch (Exception ex)
            {
                UpdatePokemonInfoTextBlock($"Unexpected error: {ex.Message}");
            }
        }

        // methods for More Info Button Click
        private void MoreInfoButton_Click(object sender, RoutedEventArgs e)
        {
            MoreInfoButton_Click();
        }
        public void MoreInfoButton_Click()
        {
            if (SelectedPokemon != null)
            {
                try
                {
                    // Navigate to DetailPage using the Frame. Passes variable info from SelectedPokemon for DetailPage to use
                    Frame.Navigate(typeof(DetailPage), SelectedPokemon);
                }
                // generalized exception catch
                catch (Exception ex)
                {
                    UpdatePokemonInfoTextBlock($"Navigation error: {ex.Message}");
                }
            }
            // Makes sure a random pokemon is selected before being able to navigated to DetailPage
            else
            {
                UpdatePokemonInfoTextBlock("! Please Select Random Pokemon Button First !");
            }
        }

        // Method to update PokemonInfoTextBlock
        public void UpdatePokemonInfoTextBlock(string text)
        {
            PokemonInfoTextBlock.Text = text;
        }

        // Method to GetPokemonInfoTextBlockText for testing purposes
        public string GetPokemonInfoTextBlockText()
        {
            return PokemonInfoTextBlock.Text;
        }


    }//end of MainPage Class
}// end of namespace