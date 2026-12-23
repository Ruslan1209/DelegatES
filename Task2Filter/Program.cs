using System;

namespace Task2Filter;

public static class Program
{
    private static int[] Filter(int[] source, Predicate<int> predicate)
    {
        int[] buffer = new int[source.Length];
        int count = 0;

        foreach (int item in source)
        {
            if (predicate(item))
            {
                buffer[count] = item;
                count++;
            }
        }

        int[] result = new int[count];
        Array.Copy(buffer, result, count);
        return result;
    }

    private static void PrintLine(string label, int[] items)
    {
        Console.WriteLine($"{label}: {string.Join(", ", items)}");
    }

    public static void Main()
    {
        int[] source = { -4, -1, 0, 3, 7, 8, 12 };

        PrintLine("Положительные", Filter(source, x => x > 0));
        PrintLine("Чётные", Filter(source, x => x % 2 == 0));
        PrintLine("Больше 5", Filter(source, x => x > 5));
    }
}

