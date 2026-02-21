using System.Threading.Tasks;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Navigation;

namespace _09___PokemonExplorer
{
    public interface IDetailPage
    {
        // New method name to avoid conflict with Page.OnNavigatedTo
        Task HandleNavigationAsync(NavigationEventArgs e);

        // Async method to display pokemon details
        Task DisplayPokemonDetailsAsync(int pokemonId);

        // Method to handle the BackButton click event
        void BackButton_Click(object sender, RoutedEventArgs e);

        // Method to update the PokemonInfoTextBlock
        void UpdatePokemonInfoTextBlock(string text);
    }
}
