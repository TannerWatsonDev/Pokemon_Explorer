using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System;

namespace _09___PokemonExplorer.Tests
{
    [TestClass]
    public class PokemonTests
    {
        [TestMethod]
        public void Constructor_ValidParameters_CreatesPokemon()
        {
            // Arrange
            int id = 1;
            string name = "Bulbasaur";
            int weight = 69;
            int height = 7;
            var types = new List<string> { "grass", "poison" };

            // Act
            var pokemon = new Pokemon(id, name, weight, height, types);

            // Assert
            Assert.AreEqual(id, pokemon.Id);
            Assert.AreEqual(name, pokemon.Name);
            Assert.AreEqual(weight, pokemon.Weight);
            Assert.AreEqual(height, pokemon.Height);
            CollectionAssert.AreEqual(types, pokemon.Types);
        }

        [TestMethod]
        public void PokemonId_InvalidValue_ThrowsException()
        {
            // Arrange
            var pokemon = new Pokemon(1, "Bulbasaur", 69, 7);

            try
            {
                // Act
                pokemon.Id = -1;

                // Fail the test if no exception is thrown
                Assert.Fail("Expected exception was not thrown.");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                // Assert
                StringAssert.Contains(ex.Message, "Id must be positive.");
            }
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void PokemonName_InvalidValue_ThrowsException()
        {
            // Arrange
            var pokemon = new Pokemon(1, "Bulbasaur", 69, 7);

            // Act
            pokemon.Name = "";

            // Assert
            Assert.AreEqual(pokemon.Name, "Name cannot be null or empty.");
        }


    }// end of pokemon tests
}// end of namespace
