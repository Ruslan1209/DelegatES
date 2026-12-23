using System;

namespace Task4Pipeline;

public static class Program
{
    private static TResult[] Map<T, TResult>(T[] source, Func<T, TResult> transform)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(transform);

        TResult[] result = new TResult[source.Length];
        for (int i = 0; i < source.Length; i++)
        {
            result[i] = transform(source[i]);
        }

        return result;
    }

    private static T Reduce<T>(T[] source, T seed, Func<T, T, T> combiner)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(combiner);

        T accumulator = seed;
        foreach (T item in source)
        {
            accumulator = combiner(accumulator, item);
        }

        return accumulator;
    }

    private static Func<T, T> Compose<T>(Func<T, T> first, Func<T, T> second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);

        return x => second(first(x));
    }

    public static void Main()
    {
        int[] data = { 1, 2, 3, 4, 5 };

        int[] squares = Map(data, x => x * x);
        Console.WriteLine($"Квадраты: {string.Join(" ", squares)}");

        int sum = Reduce(squares, 0, (acc, x) => acc + x);
        Console.WriteLine($"Сумма: {sum}");

        Func<int, int> pipeline = Compose<int>(x => x + 1, x => x * 10);
        Console.WriteLine($"Конвейер: {pipeline(4)}");
    }
}

