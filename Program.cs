using System;

class Program
{
    static void Main()
    {
        List<string> subjects =
        [
            "C#",
            "Zig",
            "Rust",
            "Java",
            "Go"
        ];
        // Make one record with data as given below
        var dataOne = new FifthSemesterData("Sarthak", 20, 27, subjects);
        // keep the data same just change a few stuffs. keep the subject consistent
        var dataTwo = dataOne with { name = "Sneha", age = 21, roll_no = 29 };

        RecordPrinter(dataOne);
        RecordPrinter(dataTwo);
    }

    static void RecordPrinter(FifthSemesterData data)
    {
        System.Console.WriteLine($"Your name is : {data.name}");
        System.Console.WriteLine($"Your age is : {data.age}");
        System.Console.WriteLine($"Your RollNo is : {data.roll_no}");
        System.Console.WriteLine("Your subjects are : ");
        foreach (var subject in data.subjects)
        {
            System.Console.WriteLine(subject);
        }
    }
}



/*
    we need"
    user name
    user age
    user roll no
    user subjects
*/
record FifthSemesterData(string name, int age, int roll_no, List<string> subjects) { }

