using System;

record Student(string Name, int Age);

class Program
{
    static void Main()
    {
        Student s1 = new("Ayush", 30);

        Student s2 = s1 with
        {
            Age = 31
        };

        Console.WriteLine(s1);
        Console.WriteLine(s2);
    }
}