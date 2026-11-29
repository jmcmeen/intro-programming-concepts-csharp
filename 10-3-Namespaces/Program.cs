using _10_3_Namespaces.Farm;
using Sea = _10_3_Namespaces.Ocean;

namespace _10_3_Namespaces
{
    /// <summary>
    /// Demonstrates namespaces, using directives, fully qualified names and aliases
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Program entry point
        /// </summary>
        static void Main()
        {
            //A namespace groups related classes together, like a folder groups files.
            //Console lives in the System namespace. Its fully qualified name is System.Console
            System.Console.WriteLine("Hello from System.Console!");

            //We don't usually type System. because ImplicitUsings in the .csproj adds
            //"using System;" (and a few others) to every file for us
            Console.WriteLine("Hello from Console!\n");

            //The using directive at the top of this file brings in the Farm namespace,
            //so we can use its classes by their short name
            Cow cow = new Cow("Bessie");
            cow.Speak();

            //Two namespaces can each have a class with the same name.
            //Farm.Horse and Ocean.Horse are different classes, and the namespace tells them apart
            Horse horse = new Horse("Trigger");
            horse.Speak();

            //Sea is an alias for _10_3_Namespaces.Ocean (see the top of this file).
            //An alias gives a namespace (or a class) a shorter or clearer name
            Sea.Horse seahorse = new Sea.Horse("Coral");
            seahorse.Speak();

            //Farm and Ocean are inside our own _10_3_Namespaces namespace, so code in here
            //can also reach them by their short names, with no using at all
            Ocean.Horse shelly = new Ocean.Horse("Shelly");
            shelly.Speak();

            //You can always use the fully qualified name instead of a using directive or alias
            _10_3_Namespaces.Ocean.Horse anotherSeahorse = new _10_3_Namespaces.Ocean.Horse("Pearl");
            anotherSeahorse.Speak();

            //Every object knows its class's full name, namespace included
            Console.WriteLine();
            Console.WriteLine(horse.GetType().FullName);
            Console.WriteLine(seahorse.GetType().FullName);
        }
    }
}