using System;

class Program
{
    static void Main()
    {
        var s1 = new Implode();
        Console.WriteLine(s1 + " Main method finished");
    }
}

class Implode
{
    public Implode()
    {
        Console.WriteLine("Constructor made.");
    }

    ~Implode()
    {
        Console.WriteLine("Destructor Executed.");
    }
}