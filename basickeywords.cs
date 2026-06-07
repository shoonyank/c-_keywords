using System;

// namespace
namespace KeywordDemo
{
    // enum
    enum Gender
    {
        Male,
        Female
    }

    class Person
    {
        // readonly
        public readonly string Country;

        // static
        public static int Count = 0;

        // property with get/set
        public string Name { get; set; }

        // init
        public int Age { get; init; }

        public Person(string country)
        {
            Country = country;
            Count++;
        }
    }

    // struct
    struct Point
    {
        public int X;
        public int Y;
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Args count = " + args.Length);

            Person p = new Person("India")
            {
                Name = "Ayush",
                Age = 30
            };

            Console.WriteLine(p.Name);
            Console.WriteLine(p.Country);

            Console.WriteLine("Person Count = " + Person.Count);

            Point point;
            point.X = 10;
            point.Y = 20;

            Console.WriteLine($"Point = {point.X},{point.Y}");

            Gender gender = Gender.Male;
            Console.WriteLine(gender);

            // is
            Console.WriteLine(p is Person);

            // sizeof
            Console.WriteLine(sizeof(int));

            // checked
            checked
            {
                int x = int.MaxValue;

                try
                {
                    x++;
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Overflow detected");
                }
            }

            // unchecked
            unchecked
            {
                int x = int.MaxValue;
                x++;
                Console.WriteLine(x);
            }
        }
    }
}