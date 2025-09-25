using System;

class Program
{
    // 1. Delegate declaration
    delegate int SumDelegate(int a, int b);

    // 2. Method to remove vowels
    static string RemoveVowels(string input)
    {
        string vowels = "aeiouAEIOU";
        string result = "";

        foreach (char c in input)
        {
            if (!vowels.Contains(c))
            {
                result += c;
            }
        }

        return result;
    }

    // 3. Method to count character occurrences
    static int CountChar(string input, char target)
    {
        int count = 0;

        foreach (char c in input)
        {
            if (c == target)
            {
                count++;
            }
        }

        return count;
    }

    static void Main()
    {
        // Question 1: Delegate
        Console.WriteLine("=== Delegate Examples ===");

        // (a) Using anonymous function
        SumDelegate sumAnon = delegate (int x, int y)
        {
            return x + y;
        };
        Console.WriteLine("Anonymous Function Sum (5 + 3): " + sumAnon(5, 3));

        // (b) Using lambda expression
        SumDelegate sumLambda = (x, y) => x + y;
        Console.WriteLine("Lambda Expression Sum (10 + 7): " + sumLambda(10, 7));


        // Question 2: Remove vowels
        Console.WriteLine("\n=== Remove Vowels ===");
        string text = "Hello World";
        Console.WriteLine("Original: " + text);
        Console.WriteLine("Without Vowels: " + RemoveVowels(text));


        // Question 3: Count character occurrences
        Console.WriteLine("\n=== Count Character Occurrences ===");
        string word = "Mississippi";
        char characterToCount = 's';
        Console.WriteLine($"The character '{characterToCount}' appears {CountChar(word, characterToCount)} times in \"{word}\".");
    }
}
