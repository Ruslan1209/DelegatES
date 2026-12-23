using System;

namespace Task3Notifications;

public delegate string Formatter(string text);

public static class Formatters
{
    public static string Prefix(string text) => "[LOG] " + text;
    public static string ToUpper(string text) => text.ToUpperInvariant();
    public static string WithLength(string text) => $"{text} ({text.Length})";
}

public static class Program
{
    private static string[] RunAll(Formatter? pipeline, string text)
    {
        if (pipeline is null)
        {
            return Array.Empty<string>();
        }

        Delegate[] subscribers = pipeline.GetInvocationList();
        string[] results = new string[subscribers.Length];

        for (int i = 0; i < subscribers.Length; i++)
        {
            Formatter formatter = (Formatter)subscribers[i];
            results[i] = formatter(text);
        }

        return results;
    }

    private static void PrintResults(string[] items)
    {
        foreach (string item in items)
        {
            Console.WriteLine(item);
        }
    }

    public static void Main()
    {
        Formatter pipeline = Formatters.Prefix;
        pipeline += Formatters.ToUpper;
        pipeline += Formatters.WithLength;

        Console.WriteLine($"Прямой вызов: {pipeline("delegates")}");

        Console.WriteLine("RunAll:");
        PrintResults(RunAll(pipeline, "delegates"));

        pipeline -= Formatters.ToUpper;

        Console.WriteLine("После удаления ToUpper:");
        PrintResults(RunAll(pipeline, "delegates"));
    }
}

