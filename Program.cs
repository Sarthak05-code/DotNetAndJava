using System;

class Program
{
    static void Main()
    {
        List<string> Subjects =
        [
            "C#",
            "Zig",
            "Rust",
            "Java",
            "Go"
        ];
        // Make one record with data as given below
        var dataOne = new FifthSemesterData("Sarthak", 20, 27, Subjects);
        // keep the data same just change a few stuffs. keep the subject consistent
        var dataTwo = dataOne with { Name = "Sneha", Age = 21, RollNo = 29 };

        RecordPrinter(dataOne);
        RecordPrinter(dataTwo);
        SimilarName(dataOne.Name, dataTwo.Name);
    }

    static void RecordPrinter(FifthSemesterData data)
    {
        Console.WriteLine($"Your Name is : {data.Name}");
        Console.WriteLine($"Your Age is : {data.Age}");
        Console.WriteLine($"Your RollNo is : {data.RollNo}");
        Console.WriteLine("Your Subjects are : ");
        foreach (var subject in data.Subjects)
        {
            Console.WriteLine(subject);
        }
    }
    // take 2 args as record name 1 and record name 2 and print if same or not
    static void SimilarName(string NameOne, string NameTwo)
    {
        if (NameOne.Equals(NameTwo))
        {
            Console.WriteLine("The name are similar");
        }
        else
        {
            Console.WriteLine("They are not the same");


        }
    }
}



/*
    we need"
    user Name
    user Age
    user roll no
    user Subjects
*/
record FifthSemesterData(string Name, int Age, int RollNo, List<string> Subjects) { }
