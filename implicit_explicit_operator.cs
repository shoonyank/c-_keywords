using System;

class Meter
{
    public double Value;

    public Meter(double value)
    {
        Value = value;
    }

    public static implicit operator Meter(double d)
    {
        return new Meter(d);
    }

    public static explicit operator double(Meter m)
    {
        return m.Value;
    }

    public static Meter operator +(Meter a, Meter b)
    {
        return new Meter(a.Value + b.Value);
    }
}

class Program
{
    static void Main()
    {
        Meter m1 = 10.5;       // implicit

        Meter m2 = 20;

        Meter m3 = m1 + m2;    // operator

        double value = (double)m3; // explicit

        Console.WriteLine(value);
    }
}