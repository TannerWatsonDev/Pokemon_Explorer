using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Navigation;

namespace _09___PokemonExplorer
{
    public sealed partial class DetailPage : Page, IDetailPage
    {
        // private field to store the selected Pokemon
        private Pokemon _pokemon;
        // creat private variable for PokemonApiNet using its interface for testing purposes
        private readonly IPokemonApiService _pokemonApiService;

        // Public property to get and set the Pokemon objects info
        public Pokemon Pokemon
        {
            get { return _pokemon; }
            set { _pokemon = value; }
        }

        // default constructor
        public DetailPage()
        {
            InitializeComponent();
            _pokemonApiService = new PokemonApiService();
        }


        // constructor with dependency injection...made for testing purposes
        public DetailPage(IPokemonApiService pokemonApiService)
        {
            if (pokemonApiService == null)
            {
                throw new ArgumentNullException(nameof(pokemonApiService), "PokemonApiService cannot be null.");
            }
            _pokemonApiService = pokemonApiService;
            InitializeComponent();
        }


        // Override method to handle navigation to this page
        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            await HandleNavigationAsync(e);
        }

        // method to handle the navigation and set the Pokemon property
        public async Task HandleNavigationAsync(NavigationEventArgs e)
        {
            if (e.Parameter is Pokemon pokemon)
            {
                // sets  private field _pokemon
                Pokemon = pokemon;
                // display Pokemon details
                await DisplayPokemonDetailsAsync(pokemon.Id); 
            }
            else
            {
                UpdatePokemonInfoTextBlock("Error: No Pokemon data provided.");
            }
        }

        // Method to display Pokemon details and its evolution chain
        public async Task DisplayPokemonDetailsAsync(int pokemonId)
        {
            try
            {
                // get pokemon species to get the evolution chain url
                var pokemonSpecies = await _pokemonApiService.GetPokemonSpeciesAsync(pokemonId);
                var evolutionChainUrl = pokemonSpecies.EvolutionChainUrl;

                // checks for null evolution chain url
                if (string.IsNullOrEmpty(evolutionChainUrl))
                {
                    UpdatePokemonInfoTextBlock("No evolution chain information available.");
                    return;
                }

                // get evolution chain
                var evolutionChain = await _pokemonApiService.GetEvolutionChainAsync(evolutionChainUrl);

                if (evolutionChain == null || !evolutionChain.AllEvolutions.Any())
                {
                    UpdatePokemonInfoTextBlock("This Pokemon does not evolve.");
                    return;
                }

                // new instance of StringBuilder to create DetailPage evolution chain text string 
                var sb = new StringBuilder();
                sb.AppendLine("Evolution Chain:\n");

                // Variable to keep track of indentation level
                int indentLevel = 0;
                // loop through each pokemon object's evolutions in evolutionchain, and adds it to the stringbuilder using the ToStringWithIndent method from Pokemon.cs. 
                foreach (var pokemonName in evolutionChain.AllEvolutions)
                {
                    try
                    {
                        // get pokemon basic info by name
                        var pokemon = await _pokemonApiService.GetPokemonByNameAsync(pokemonName);

                        // add pokemon basic info to the StringBuilder with appropriate indentation
                        sb.AppendLine(pokemon.ToStringWithIndent(indentLevel) + "\n");

                        // increase indent level for each pokemon object in the evolution chain
                        indentLevel += 2;
                    }
                    // generalized exception catch
                    catch (Exception ex)
                    {
                        sb.AppendLine($"Error fetching Pokemon details for {pokemonName}: {ex.Message}");
                    }
                }
                // updates the TextBlock for displaying the Pokemon.cs ToString, which uses ToStringWithIndent for formatting
                UpdatePokemonInfoTextBlock(sb.ToString());
            }
            // generalized exception catch
            catch (Exception ex)
            {
                UpdatePokemonInfoTextBlock($"Unexpected error: {ex.Message}");
            }
        }// end of DisplayPokemonDetailsAsync

        // method used for Testing HandleNavigationAsync
        public async Task TestHandleNavigationAsync(Pokemon pokemon)
        {
            if (pokemon != null)
            {
                // set the private field _pokemon
                Pokemon = pokemon;
                // get and display Pokemon details
                await DisplayPokemonDetailsAsync(pokemon.Id); 
            }
            else
            {
                UpdatePokemonInfoTextBlock("Error: No Pokemon data provided.");
            }
        }

        // event handler for back button
        public void BackButton_Click(object sender, RoutedEventArgs e)
        {

                // navigate back to the MainPage using MainPage cache
                App.TryGoBack();
        }

        // method to return the string from the text block
        public string GetPokemonInfoTextBlockText()
        {
            return PokemonInfoTextBlock.Text;
        }

        // method to update the textblock
        public void UpdatePokemonInfoTextBlock(string text)
        {
            PokemonInfoTextBlock.Text = text;
        }



    }// end of DetailPage class
}// end of namespace