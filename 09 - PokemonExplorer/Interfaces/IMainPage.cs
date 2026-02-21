using System;
using System.Threading.Tasks;
using Windows.UI.Xaml.Navigation;

namespace _09___PokemonExplorer
{
    public interface IMainPage
    {
        void HandleNavigation(NavigationEventArgs e);

        Task RandomPokemonButton_ClickAsync();

        void MoreInfoButton_Click();

        void UpdatePokemonInfoTextBlock(string text);
    }
}
