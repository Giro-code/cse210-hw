using System;

class Program
{
    static void Main(string[] args)
    {
        Assignment assignment = new Assignment("Ana Torres", "Geometry");
        Console.WriteLine(assignment.GetSummary());

        MathAssignment mathAssignment = new MathAssignment("Ana Torres", "Geometry", "4.2", "3-9");

        Console.WriteLine(mathAssignment.GetSummary());
        Console.WriteLine(mathAssignment.GetHomeworkList());

        WritingAssignment writingAssignment = new WritingAssignment("Ana Torres", "Astronomy", "The Solar System");

        Console.WriteLine(writingAssignment.GetSummary());
        Console.WriteLine(writingAssignment.GetWritingInformation());
    }
}
