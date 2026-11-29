namespace _10_3_Namespaces.Farm
{
    /// <summary>
    /// Models a Cow that lives on the farm
    /// </summary>
    internal class Cow
    {
        private string _name;

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="name">The cow's name</param>
        public Cow(string name)
        {
            _name = name;
        }

        /// <summary>
        /// Prints what the cow says
        /// </summary>
        public void Speak()
        {
            Console.WriteLine($"{_name} the cow says Moo!");
        }
    }

    /// <summary>
    /// Models a Horse that lives on the farm
    /// </summary>
    internal class Horse
    {
        private string _name;

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="name">The horse's name</param>
        public Horse(string name)
        {
            _name = name;
        }

        /// <summary>
        /// Prints what the horse says
        /// </summary>
        public void Speak()
        {
            Console.WriteLine($"{_name} the farm horse says Neigh!");
        }
    }
}