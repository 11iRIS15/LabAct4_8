using System;
using System.Collections.Generic;
using System.Linq;

class Activity8
{
    static void Main()
    {
        List<int> numbers = new List<int>();

        Console.WriteLine("Enter 10 numbers:");
        for (int i = 0; i < 10; i++)
            numbers.Add(int.Parse(Console.ReadLine()));

        List<int> filtered = numbers.Where(n => n > 50).ToList();

        Console.WriteLine($"\nOriginal count: {numbers.Count}");
        Console.WriteLine($"Filtered count (>50): {filtered.Count}");
    }
}

