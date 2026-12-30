using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter a number : ");
        if (int.TryParse(Console.ReadLine(), out int correct))
        {
            if (correct == 5)
            {
                Console.WriteLine($"Correct, the number is : {correct}");
            }
            else
            {
                Console.WriteLine($"The number is : {correct}");
            }
        }
        else
        {
            Console.WriteLine($"You wrote something wrong : {correct}");
        }
    }
}
