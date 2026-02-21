using System;
using System.Collections.Generic;
using System.Text;

namespace _09___PokemonExplorer
{
    public class Pokemon
    {
        // Private fields
        private int _id;
        private string _name;
        private int _weight;
        private int _height;
        private List<string> _types;
        private EvolutionChain _evolutionChain;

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

        public int Weight
        {
            get { return _weight; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException("Weight cannot be negative.");
                }
                _weight = value;
            }
        }

        public int Height
        {
            get { return _height; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException("Height cannot be negative.");
                }
                _height = value;
            }
        }

        public List<string> Types
        {
            get { return _types; }
            set
            {
                // empty list if null
                if (value == null)
                {
                    _types = new List<string>(); 
                }
                else
                {
                    _types = value;
                }
            }
        }

        public EvolutionChain EvolutionChain
        {
            get { return _evolutionChain; }
            set { _evolutionChain = value; }
        }

        // Constructor with optional parameters
        public Pokemon(int id, string name, int weight, int height, List<string> types = null, EvolutionChain evolutionChain = null)
        {
            Id = id;
            Name = name;
            Weight = weight;
            Height = height;

            // empty list if null
            if (types == null)
            {
                _types = new List<string>();
            }
            else
            {
                _types = types;
            }
            
            EvolutionChain = evolutionChain;
        }

        // ToString Override to display info with optional indentation
        public string ToStringWithIndent(int indentLevel)
        {
            // creates indent variable passing through the value from indentLevel
            var indent = new string(' ', indentLevel);
            // creates new StringBuilder
            var sb = new StringBuilder();

            // appends string to sb
            sb.Append($"{indent}Types: ");
            // checks if there are any types to display
            if (Types.Count > 0)
            {
                sb.Append(string.Join(", ", Types));
            }
            // otherwise display this message
            else
            {
                sb.Append("None");
            }
            // appends blank line to stringbuilder
            sb.AppendLine();
            // return this string
            return $"{indent}Pokemon: {Name}\n\n" +
                   $"{indent}Id: {Id}\n\n" +
                   $"{indent}Weight: {ConvertToKilograms(Weight)} kg\n\n" +
                   $"{indent}Height: {ConvertToMeters(Height)} m\n\n" +
                   sb.ToString();
        }

        // takes the string from ToStringWithIndent and overrides the ToString method in order to include indentation
        public override string ToString()
        {
            // default behavior without indentation
            return ToStringWithIndent(0);
        }

        // method to convert weight from hectograms to kilograms
        public static double ConvertToKilograms(int hectograms)
        {
            if (hectograms < 0)
            {
                throw new ArgumentOutOfRangeException("Weight in hectograms cannot be negative.");
            }
            return hectograms * 0.1;
        }

        // method to convert height from decimeters to meters
        public static double ConvertToMeters(int decimeters)
        {
            if (decimeters < 0)
            {
                throw new ArgumentOutOfRangeException("Height in decimeters cannot be negative.");
            }
            return decimeters * 0.1;
        }



    }// Pokemon class
}// end of namespace