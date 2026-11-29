namespace _15_1_LookingAhead
{
    /// <summary>
    /// A look ahead at collections: List, which grows as you add to it, compared with arrays
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Program entry point
        /// </summary>
        static void Main()
        {
            /*------------------the problem with arrays-------------------*/
            //An array's size is fixed when it is created. In 13-3-ArrayResizing we had to
            //make a bigger array and copy everything over by hand just to add one more element
            string[] array = new string[3];
            array[0] = "a";
            array[1] = "b";
            array[2] = "c";
            //array[3] = "d"; //IndexOutOfRangeException: there is no room

            /*------------------List<T>-------------------*/
            //A List<T> does that copying for us, so it can grow and shrink. (It also keeps
            //spare room and doubles it when full, so it doesn't copy on every Add)
            //The T in angle brackets is the type of thing the list holds
            List<string> list = new List<string>();
            list.Add("a");
            list.Add("b");
            list.Add("c");
            list.Add("d");
            list.Add("e");

            //Count is a list's version of an array's Length
            Console.WriteLine($"array.Length is {array.Length}, list.Count is {list.Count}");

            //A list can be indexed and looped over just like an array.
            //(An index past the end throws ArgumentOutOfRangeException for a list)
            Console.WriteLine($"list[0] is {list[0]}");
            foreach (string s in list)
            {
                Console.Write($"{s} ");
            }
            Console.WriteLine("\n");

            /*------------------adding and removing-------------------*/
            List<int> scores = new List<int> { 88, 72, 95 };
            PrintList("starting scores", scores);

            scores.Add(64);
            PrintList("after Add(64)", scores);

            scores.Insert(0, 100);
            PrintList("after Insert(0, 100)", scores);

            //Remove takes a VALUE: it removes the first 72 it finds (and returns false if there isn't one)
            scores.Remove(72);
            PrintList("after Remove(72)", scores);

            //RemoveAt takes an INDEX. With a List<int> both take an int, so be careful which you mean
            scores.RemoveAt(scores.Count - 1);
            PrintList("after RemoveAt(last index)", scores);

            /*------------------searching and sorting-------------------*/
            Console.WriteLine($"Contains(95): {scores.Contains(95)}");
            Console.WriteLine($"IndexOf(95): {scores.IndexOf(95)}");

            scores.Sort();
            PrintList("after Sort()", scores);

            scores.Reverse();
            PrintList("after Reverse()", scores);

            //Max, Min and Average come from LINQ, which the next course covers
            Console.WriteLine($"highest: {scores.Max()}, lowest: {scores.Min()}, average: {scores.Average():F1}\n");

            /*------------------a list that grows from input-------------------*/
            //With an array we would have to guess how many names are coming. A list just grows
            List<string> names = new List<string>();
            Console.WriteLine("Enter names, one per line. Press Enter on a blank line to stop.");

            string? input = Console.ReadLine();
            while (!string.IsNullOrWhiteSpace(input))
            {
                names.Add(input.Trim());
                input = Console.ReadLine();
            }

            if (names.Count == 0)
            {
                Console.WriteLine("You didn't enter any names.");
            }
            else
            {
                Console.WriteLine($"Names entered ({names.Count}): {string.Join(", ", names)}");
            }

            //Coming up next: the List<T> class is one of many generic collections.
            //Dictionary<TKey, TValue>, Queue<T> and Stack<T> are covered in the next courses
        }

        /// <summary>
        /// Prints a label and every number in a list on one line
        /// </summary>
        /// <param name="label">What to print before the numbers</param>
        /// <param name="numbers">The numbers to print</param>
        static void PrintList(string label, List<int> numbers)
        {
            Console.WriteLine($"{label}: {string.Join(", ", numbers)}");
        }
    }
}