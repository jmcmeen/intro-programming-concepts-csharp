namespace _06_1_AdvancedMethods
{
    /// <summary>
    /// A program that demonstrates optional parameters, named arguments, ref, out and params
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Program entry point
        /// </summary>
        static void Main()
        {
            /*------------------optional parameters-------------------*/
            //An optional parameter has a default value, so the caller can leave it out
            PrintBanner("Advanced Methods");
            PrintBanner("Advanced Methods", '*');
            PrintBanner("Advanced Methods", '=', 30);

            /*------------------named arguments-------------------*/
            //Named arguments let you pass values by parameter name, in any order.
            //They make calls easier to read, and let you skip optional parameters in the middle
            PrintBanner(width: 20, title: "Named!");
            PrintBanner("Skip the symbol", width: 40);

            /*------------------pass by reference with ref-------------------*/
            //In 05-1-Methods we saw that value types are passed by value, so a method
            //gets its own copy. The ref keyword passes the variable itself instead,
            //so changes made inside the method are seen by the caller
            int score = 10;
            Console.WriteLine($"score before AddBonus is {score}");
            AddBonus(ref score);
            Console.WriteLine($"score after AddBonus is {score}\n");

            //swapping two variables is a classic use of ref
            int a = 1;
            int b = 2;
            Swap(ref a, ref b);
            Console.WriteLine($"after Swap, a is {a} and b is {b}\n");

            /*------------------out parameters-------------------*/
            //An out parameter lets a method hand back more than one value.
            //The method must assign it before returning
            Divide(17, 5, out int quotient, out int remainder);
            Console.WriteLine($"17 / 5 is {quotient} remainder {remainder}");

            //int.TryParse uses out: it returns true or false, and puts the converted number
            //in its out parameter. Unlike Convert.ToInt32, it doesn't crash on bad input
            Console.Write("Enter a whole number: ");
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int number))
            {
                Console.WriteLine($"{number} squared is {(long)number * number}\n");
            }
            else
            {
                Console.WriteLine($"'{input}' is not a whole number\n");
            }

            /*------------------params arrays-------------------*/
            //params lets the caller pass any number of arguments, which arrive as an array
            Console.WriteLine(Sum());
            Console.WriteLine(Sum(5));
            Console.WriteLine(Sum(1, 2, 3, 4, 5));

            //you can also pass an array directly
            int[] values = { 10, 20, 30 };
            Console.WriteLine(Sum(values));
        }

        /// <summary>
        /// Prints a title between two lines of symbols
        /// </summary>
        /// <param name="title">The text to print</param>
        /// <param name="symbol">The symbol used for the lines, '-' if not given</param>
        /// <param name="width">How many symbols wide the lines are, 36 if not given</param>
        static void PrintBanner(string title, char symbol = '-', int width = 36)
        {
            string line = new string(symbol, width);
            Console.WriteLine(line);
            Console.WriteLine(title);
            Console.WriteLine(line + "\n");
        }

        /// <summary>
        /// Adds 5 bonus points to a score passed by reference
        /// </summary>
        /// <param name="points">The score to change</param>
        static void AddBonus(ref int points)
        {
            points += 5;
        }

        /// <summary>
        /// Swaps the values of two variables
        /// </summary>
        /// <param name="first">The first variable</param>
        /// <param name="second">The second variable</param>
        static void Swap(ref int first, ref int second)
        {
            int temp = first;
            first = second;
            second = temp;
        }

        /// <summary>
        /// Divides two whole numbers and hands back both the quotient and the remainder
        /// </summary>
        /// <param name="dividend">The number being divided</param>
        /// <param name="divisor">The number to divide by</param>
        /// <param name="quotient">How many times the divisor goes into the dividend</param>
        /// <param name="remainder">What is left over</param>
        static void Divide(int dividend, int divisor, out int quotient, out int remainder)
        {
            quotient = dividend / divisor;
            remainder = dividend % divisor;
        }

        /// <summary>
        /// Adds up any number of whole numbers
        /// </summary>
        /// <param name="numbers">The numbers to add</param>
        /// <returns>The sum of the numbers, 0 if there are none</returns>
        static int Sum(params int[] numbers)
        {
            int total = 0;

            foreach (int n in numbers)
            {
                total += n;
            }

            return total;
        }
    }
}