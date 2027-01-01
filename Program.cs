using System;

class Program
{
    static void Main()
    {
        Dog d = new();
        d.Eat();

    }
}

class Animal
{
    public void Eat()
    {
        Console.WriteLine("Animal is eating");
    }
}

class Dog : Animal
{
    public new void Eat()
    {
        base.Eat();
        Console.WriteLine("Dog is eating");
    }
}
