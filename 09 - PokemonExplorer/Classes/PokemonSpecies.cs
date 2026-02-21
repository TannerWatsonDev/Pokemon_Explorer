using System;

namespace _09___PokemonExplorer
{
    public class PokemonSpecies
    {
        // Private fields
        private int _id;
        private string _name;
        private string _evolutionChainUrl;

        // Public properties
        public int Id
        {
            get { return _id; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException("Id must be positive.");
                }
                _id = value;
            }
        }

        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Name cannot be null or empty.");
                }
                _name = value;
            }
        }

        public string EvolutionChainUrl
        {
            get { return _evolutionChainUrl; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("EvolutionChainUrl cannot be null or empty.");
                }
                _evolutionChainUrl = value;
            }
        }

        // Constructor
        public PokemonSpecies(int id, string name, string evolutionChainUrl)
        {
            Id = id;
            Name = name;
            EvolutionChainUrl = evolutionChainUrl;
        }
    }// end of pokemon species class
}// end of namespace