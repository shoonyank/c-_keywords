using System;

class Program
{
    static void DoubleValue(ref int value)
    {
        value *= 2;
    }

    static void GetValues(out int x, out int y)
    {
        x = 10;
        y = 20;
    }

    static void Display(in int value)
    {
        Console.WriteLine(value);
    }

    static int Sum(params int[] numbers)
    {
        int total = 0;

        foreach (var n in numbers)
            total += n;

        return total;
    }

    static void Main()
    {
        int a = 5;

        DoubleValue(ref a);

        Console.WriteLine(a);

        GetValues(out int x, out int y);

        Console.WriteLine($"{x} {y}");

        Display(in a);

        Console.WriteLine(Sum(1,2,3,4,5));
    }
}