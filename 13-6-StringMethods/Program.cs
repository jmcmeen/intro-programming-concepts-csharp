namespace _13_6_StringMethods
{
    /// <summary>
    /// A program that demonstrates common string methods, chars and formatting output
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Program entry point
        /// </summary>
        static void Main()
        {
            string sentence = "  The quick brown fox jumps over the lazy dog.  ";

            /*------------------strings never change-------------------*/
            //Strings are immutable: no string method changes the original string.
            //Each one returns a brand new string, so we have to keep the result
            sentence.Trim();
            Console.WriteLine($"[{sentence}]  <- Trim() alone did nothing");

            sentence = sentence.Trim();
            Console.WriteLine($"[{sentence}]  <- now we kept the result\n");

            /*------------------length and indexing-------------------*/
            Console.WriteLine($"Length: {sentence.Length}");
            Console.WriteLine($"First char: {sentence[0]}, last char: {sentence[sentence.Length - 1]}\n");

            /*------------------changing case-------------------*/
            Console.WriteLine(sentence.ToUpper());
            Console.WriteLine(sentence.ToLower());
            Console.WriteLine();

            /*------------------searching-------------------*/
            Console.WriteLine($"Contains(\"fox\"): {sentence.Contains("fox")}");
            Console.WriteLine($"StartsWith(\"The\"): {sentence.StartsWith("The")}");
            Console.WriteLine($"EndsWith(\".\"): {sentence.EndsWith(".")}");

            //IndexOf returns the index of the first place the text starts, or -1 if it isn't there
            Console.WriteLine($"IndexOf(\"fox\"): {sentence.IndexOf("fox")}");
            Console.WriteLine($"IndexOf(\"cat\"): {sentence.IndexOf("cat")}");
            Console.WriteLine($"LastIndexOf('o'): {sentence.LastIndexOf('o')}\n");

            /*------------------pieces of a string-------------------*/
            //Substring(start, length) copies length characters starting at start
            int foxIndex = sentence.IndexOf("fox");
            Console.WriteLine($"Substring({foxIndex}, 3): {sentence.Substring(foxIndex, 3)}");

            //Substring(start) copies everything from start to the end
            Console.WriteLine($"Substring({foxIndex}): {sentence.Substring(foxIndex)}");

            //Replace swaps every match for something else
            Console.WriteLine(sentence.Replace("dog", "cat"));
            Console.WriteLine();

            /*------------------splitting and joining-------------------*/
            //Split breaks a string into an array at each separator
            string csvLine = "Ada,Grace,Alan,Margaret";
            string[] names = csvLine.Split(',');
            Console.WriteLine($"Split found {names.Length} names:");
            foreach (string name in names)
            {
                Console.WriteLine($"  {name}");
            }

            //Join does the opposite: it glues an array back together
            Console.WriteLine(string.Join(" | ", names));
            Console.WriteLine();

            /*------------------comparing strings-------------------*/
            string a = "hello";
            string b = "HELLO";
            Console.WriteLine($"a == b: {a == b}");
            //Ordinal compares the raw character codes and ignores language rules: the right
            //choice for passwords, file names and keys. OrdinalIgnoreCase does the same, ignoring case
            Console.WriteLine($"a.Equals(b, StringComparison.OrdinalIgnoreCase): {a.Equals(b, StringComparison.OrdinalIgnoreCase)}");

            //string.IsNullOrWhiteSpace is the safe way to check user input for "nothing typed"
            Console.WriteLine($"IsNullOrWhiteSpace(\"   \"): {string.IsNullOrWhiteSpace("   ")}\n");

            /*------------------chars-------------------*/
            //A string is a sequence of chars, so we can loop over it.
            //The char type has static methods to ask what kind of character each one is
            string password = "Secret42!?";
            int letters = 0;
            int digits = 0;
            int uppers = 0;
            int others = 0;

            foreach (char c in password)
            {
                if (char.IsLetter(c))
                {
                    letters++;
                }
                if (char.IsDigit(c))
                {
                    digits++;
                }
                if (char.IsUpper(c))
                {
                    uppers++;
                }
                if (!char.IsLetterOrDigit(c))
                {
                    others++;
                }
            }

            Console.WriteLine($"\"{password}\" has {letters} letters ({uppers} uppercase), {digits} digits and {others} other characters");

            //Every char is stored as a number. Casting shows it
            Console.WriteLine($"'A' is stored as {(int)'A'}, and 66 is '{(char)66}'\n");

            /*------------------formatting output-------------------*/
            double price = 1234.5;
            double ratio = 0.4567;
            int count = 42;

            //A format string goes after a colon inside the braces.
            //N2, F2, C and P1 follow your computer's region settings, so you may see a different
            //currency symbol, a decimal comma or different spacing. That is expected
            Console.WriteLine($"F2 (two decimal places): {price:F2}");
            Console.WriteLine($"N2 (thousands separator, two decimals): {price:N2}");
            Console.WriteLine($"C (currency): {price:C}");
            Console.WriteLine($"P1 (percent): {ratio:P1}");
            Console.WriteLine($"D5 (pad with zeros): {count:D5}");

            //A number after a comma sets the width: positive pads on the left (right-aligned),
            //negative pads on the right (left-aligned). Handy for tables. A value longer than the
            //width is never cut off; it just pushes the rest of the line over
            Console.WriteLine();
            Console.WriteLine($"{"Item",-10}{"Price",10}");
            Console.WriteLine($"{"Apple",-10}{0.5,10:C}");
            Console.WriteLine($"{"Notebook",-10}{3.25,10:C}");
            Console.WriteLine($"{"Backpack",-10}{29.99,10:C}");
        }
    }
}