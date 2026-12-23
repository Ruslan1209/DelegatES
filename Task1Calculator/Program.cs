using System;

namespace Task1Calculator;

public delegate int Operation(int a, int b);

public static class Calculator
{
    public static int Add(int a, int b) => a + b;
    public static int Subtract(int a, int b) => a - b;
    public static int Multiply(int a, int b) => a * b;
    public static int Divide(int a, int b) => a / b;

    public static Operation? GetOperation(char sign)
    {
        return sign switch
        {
            '+' => Add,
            '-' => Subtract,
            '*' => Multiply,
            '/' => Divide,
            _ => null
        };
    }
}

public static class Program
{
    public static void Main()
    {
        Console.Write("Введите первое число: ");
        int a = int.Parse(Console.ReadLine()!);

        Console.Write("Введите второе число: ");
        int b = int.Parse(Console.ReadLine()!);

        Console.Write("Введите операцию (+ / - *): ");
        char sign = Console.ReadLine()![0];

        Operation op = Calculator.GetOperation(sign);

        if (op is null)
        {
            Console.WriteLine("Неизвестная операция");
            return;
        }

        if (sign == '/' && b == 0)
        {
            Console.WriteLine("Деление на ноль");
            return;
        }

        int result = op(a, b);
        Console.WriteLine($"{a} {sign} {b} = {result}");
    }
}

