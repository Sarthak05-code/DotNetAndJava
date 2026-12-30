using System;

class Program
{
    static void Main()
    {
        var ans = IsAnagram("adam", "MADA");
        var answer = IsPalindrome("madam");


        Console.WriteLine(ans ? "It is an Anagram" : "It is not an Anagram");
        Console.WriteLine(answer ? "It is a Palindrome" : "It is not a Palindrome");

        var name = "Sarthak";
        char[] name_in_char = ['S' , 'a' , 'r' , 't' , 'h' , 'a' , 'k'];

        Console.WriteLine(name.SequenceEqual(name_in_char)); // will print equal


    }

    static bool IsAnagram(string one, string two)
    {

        if (one.Length == two.Length)
        {
            char[] letter1 = one.ToLowerInvariant().ToCharArray();
            char[] letter2 = two.ToLowerInvariant().ToCharArray();



            Array.Sort(letter1);
            Array.Sort(letter2);

            return letter1.SequenceEqual(letter2);
        }
        Console.WriteLine("[NOTICE] : They are not the same length");
        return false;
    }

    static bool IsPalindrome(string text)
    {
        string cleaned = text.ToLowerInvariant();
        char[] reversed = cleaned.ToCharArray();
        Array.Reverse(reversed);

        return cleaned.SequenceEqual(reversed);
    }
}
