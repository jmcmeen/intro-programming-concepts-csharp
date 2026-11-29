namespace _10_3_Namespaces.Ocean
{
    /// <summary>
    /// Models a Horse that lives in the ocean (a seahorse). It has the same class name
    /// as Farm.Horse, but it lives in a different namespace, so the two don't clash.
    /// </summary>
    internal class Horse
    {
        private string _name;

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="name">The seahorse's name</param>
        public Horse(string name)
        {
            _name = name;
        }

        /// <summary>
        /// Prints what the seahorse says
        /// </summary>
        public void Speak()
        {
            Console.WriteLine($"{_name} the seahorse says ...blub!");
        }
    }
}