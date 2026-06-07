using System;
using System.Linq;

class Program
{
    static void Main()
    {
        int[] numbers = { 5, 2, 7, 1, 9 };

        var result =
            from n in numbers
            where n > 3
            orderby n descending
            select n;

        foreach (var item in result)
        {
            Console.WriteLine(item);
        }
    }
}