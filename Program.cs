
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        ProcessData(10, 20, 30, 40, 50);
        ProcessData("Java", "C#", "Go", "Rust");
        ProcessData(1.2, 3.4, 5.6, 7.8);

        ProcessData<int>();

        List<int> numbers = [100, 200, 300, 400];

        ProcessList(numbers);

        FindElement(numbers, 300);
        FindElement(numbers, 999);

        Console.WriteLine(GetMaximum(10, 20, 30));
        Console.WriteLine(GetMaximum("Sarthak" , "Sagar" , "Sneha"));
        Console.WriteLine(GetMaximum(10.2, 20.4, 30.6));
    }

    static void ProcessData<T>(params T[] items)
        where T : notnull
    {
        DisplayData(items);
    }

    static void DisplayData<T>(IEnumerable<T> items)
    {
        T[] data = [.. items];

        Console.WriteLine($"Current Data Type -> {typeof(T).Name}");
        Console.WriteLine($"Number of elements: {data.Length}");

        foreach (var item in data)
        {
            Console.Write($"{item} ");
        }

        Console.WriteLine();

        if (data.Length > 0)
        {
            Console.WriteLine(
                $"First Element: {data[0]} and Last Element: {data[^1]}"
            );
        }
        else
        {
            Console.WriteLine("Collection is empty.");
        }

        Console.WriteLine();
    }

    static void FindElement<T>(IEnumerable<T> values, T needle)
    {
        if (values.Contains(needle))
        {
            Console.WriteLine($"The value {needle} exists.");
        }
        else
        {
            Console.WriteLine($"The value {needle} doesn't exist.");
        }
    }

    static void ProcessList<T>(List<T> values)
    {
        Console.WriteLine("Printing via Process List");
        DisplayData(values);
    }

    static T? GetMaximum<T>(params T[] values) where T : IComparable<T>
    {
        using var enumerator = values.AsEnumerable().GetEnumerator();

        if (!enumerator.MoveNext())
        {
            Console.WriteLine("Your list is empty");
            return default; // Returns null for reference types, or 0/false for value types
        }

        T max = enumerator.Current;

        while (enumerator.MoveNext())
        {
            // If the current item is greater than max, CompareTo returns a value > 0
            if (enumerator.Current.CompareTo(max) > 0)
            {
                max = enumerator.Current;
            }
        }

        return max;
    }
}
