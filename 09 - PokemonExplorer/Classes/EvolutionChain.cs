using System;
using System.Collections.Generic;

namespace _09___PokemonExplorer
{
    public class EvolutionChain
    {
        // Private field to hold details of all Pokemon in the evolution chain
        private List<string> _allEvolutions;

        // Public property with a getter and a private setter
        public List<string> AllEvolutions
        {
            get { return _allEvolutions; }
            private set
            {
                // makes sure list is never null
                if (value == null)
                {
                    _allEvolutions = new List<string>();
                }
                else
                {
                    _allEvolutions = value;
                }
            }
        }

        // Constructor to initialize the EvolutionChain
        public EvolutionChain(List<string> allEvolutions)
        {
            // Use the property setter to handle initialization
            AllEvolutions = allEvolutions;
        }
    }// end of evolution chain class
}// end of namespace