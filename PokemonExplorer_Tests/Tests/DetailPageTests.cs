using _09___PokemonExplorer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Windows.UI.Xaml.Navigation;
using Windows.UI.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting.AppContainer;
using Windows.ApplicationModel.Core;
using System;

namespace _09___PokemonExplorer.Tests
{
    // Create a mock NavigationEventArgs helper class
    public static class NavigationEventArgsHelper
    {
        public static NavigationEventArgs CreateMock(object parameter)
        {
            var mock = new Mock<NavigationEventArgs>();
            mock.SetupGet(arg => arg.Parameter).Returns(parameter);
            return mock.Object;
        }
    }

    [TestClass]
    public class DetailPageTests
    {
        [TestMethod]
        [UITestMethod]
        public async Task TestDetailPageNavigation()
        {
            // Arrange
            var mockService = new Mock<IPokemonApiService>();

            var pokemon = new Pokemon(1, "Pikachu", 60, 40);
            var pokemonSpecies = new PokemonSpecies(1, "Pikachu", "fakeUrl");
            var evolutionChain = new EvolutionChain(new List<string> { "pikachu", "raichu" });

            // Setup mock service to return the expected data
            mockService.Setup(s => s.GetPokemonSpeciesAsync(1)).ReturnsAsync(pokemonSpecies);
            mockService.Setup(s => s.GetEvolutionChainAsync("fakeUrl")).ReturnsAsync(evolutionChain);
            mockService.Setup(s => s.GetPokemonByNameAsync("pikachu")).ReturnsAsync(pokemon);
            mockService.Setup(s => s.GetPokemonByNameAsync("raichu")).ReturnsAsync(new Pokemon(2, "Raichu", 30, 80));

            // Initialize DetailPage on UI thread
            await CoreApplication.MainView.CoreWindow.Dispatcher.RunAsync(
                CoreDispatcherPriority.Normal, async () =>
                {
                    var detailPage = new DetailPage(mockService.Object);

                    // Create a NavigationEventArgs mock
                    var navigationEventArgs = NavigationEventArgsHelper.CreateMock(pokemon);

                    // Act
                    await detailPage.HandleNavigationAsync(navigationEventArgs);

                    // Assert
                    var expectedText = "Evolution Chain:\n" +
                                       "Pikachu\n" +
                                       "  Id: 1\n" +
                                       "  Weight: 6.0 kg\n" +
                                       "  Height: 4.0 m\n" +
                                       "\n" +
                                       "  Raichu\n" +
                                       "    Id: 2\n" +
                                       "    Weight: 3.0 kg\n" +
                                       "    Height: 8.0 m\n";

                    Assert.AreEqual(expectedText, detailPage.GetPokemonInfoTextBlockText());
                });
        }// end of TestDetailPageNavigation



    }// end of DetailPageTests Class
}//end of namesapce