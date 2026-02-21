using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace _09___PokemonExplorer.Tests
{
    [TestClass]
    public class PokemonSpeciesTests
    {
        [TestMethod]
        public void Constructor_ValidParameters_CreatesPokemonSpecies()
        {
            // Arrange
            int id = 1;
            string name = "Bulbasaur";
            string evolutionChainUrl = "http://example.com/evolution/1";

            // Act
            var species = new PokemonSpecies(id, name, evolutionChainUrl);

            // Assert
            Assert.AreEqual(id, species.Id);
            Assert.AreEqual(name, species.Name);
            Assert.AreEqual(evolutionChainUrl, species.EvolutionChainUrl);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void PokemonId_InvalidValue_ThrowsException()
        {
            // Arrange
            var species = new PokemonSpecies(1, "Bulbasaur", "http://example.com/evolution/1");

            // Act
            species.Id = -1;
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void PokemonName_InvalidValue_ThrowsException()
        {
            // Arrange
            var species = new PokemonSpecies(1, "Bulbasaur", "http://example.com/evolution/1");

            // Act
            species.Name = "";
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void PokemonEvolutionChainUrl_InvalidValue_ThrowsException()
        {
            // Arrange
            var species = new PokemonSpecies(1, "Bulbasaur", "http://example.com/evolution/1");

            // Act
            species.EvolutionChainUrl = "";
        }

        [TestMethod]
        public void PokemonId_ValidValue_DoesNotThrowException()
        {
            // Arrange
            var species = new PokemonSpecies(1, "Bulbasaur", "http://example.com/evolution/1");

            // Act
            species.Id = 2;

            // Assert
            Assert.AreEqual(2, species.Id);
        }

        [TestMethod]
        public void PokemonName_ValidValue_DoesNotThrowException()
        {
            // Arrange
            var species = new PokemonSpecies(1, "Bulbasaur", "http://example.com/evolution/1");

            // Act
            species.Name = "Ivysaur";

            // Assert
            Assert.AreEqual("Ivysaur", species.Name);
        }

        [TestMethod]
        public void PokemonEvolutionChainUrl_ValidValue_DoesNotThrowException()
        {
            // Arrange
            var species = new PokemonSpecies(1, "Bulbasaur", "http://example.com/evolution/1");

            // Act
            species.EvolutionChainUrl = "http://example.com/evolution/2";

            // Assert
            Assert.AreEqual("http://example.com/evolution/2", species.EvolutionChainUrl);
        }

    }// end of PokemonSpeciesTests class
}// end of namespace
