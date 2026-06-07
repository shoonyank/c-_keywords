using System;

class Animal
{
    protected string Name;

    public Animal(string name)
    {
        Name = name;
    }

    public virtual void Speak()
    {
        Console.WriteLine("Animal speaks");
    }
}

class Dog : Animal
{
    public Dog(string name)
        : base(name)     // base
    {
    }

    public override void Speak()
    {
        Console.WriteLine(this.Name + " barks"); // this
    }
}

class Program
{
    static void Main()
    {
        Dog dog = new Dog("Tommy");
        dog.Speak();
    }
}