// See https://aka.ms/new-console-template for more information

// Challenge Lab 4.

/* Write a C# Program to take user input for:

⦁	Student ID
⦁	Student name
⦁	Other student info
⦁	Student grades

Design the appropriate classes.

Then calculate for a chosen student the total of all grades, GPA and class percentile.

OBJECT Student

        - ID
        - Name

OBJECT Grade
       - GradeId
       - StudentId
       - Grade
       - GradeDate*/

using System;
using System.Collections.Generic;
using System.Linq;

public class StudentGradeSystem
{
    public static void Main()
    {
        Console.WriteLine("=== Challenge Lab 4 (Simple) ===\n");

        var students = new List<Student>();
        int nextGradeId = 1;

        Console.Write("How many students? ");
        int n = int.Parse(Console.ReadLine()!);

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"\n--- Student #{i + 1} ---");
            Console.Write("Student ID: ");
            int id = int.Parse(Console.ReadLine()!);

            Console.Write("First Name: ");
            string first = Console.ReadLine()!;
            Console.Write("Last Name: ");
            string last = Console.ReadLine()!;
            Console.Write("Other info (e.g., Major): ");
            string other = Console.ReadLine()!;

            var s = new Student
            {
                Id = id,
                FirstName = first,
                LastName = last,
                OtherInfo = other
            };

            Console.Write("How many grades for this student? ");
            int gcount = int.Parse(Console.ReadLine()!);

            for (int g = 0; g < gcount; g++)
            {
                Console.Write($"  Grade #{g + 1} (0–100): ");
                double gradeValue = double.Parse(Console.ReadLine()!);

                s.Grades.Add(new Grade
                {
                    GradeId = nextGradeId++,
                    StudentId = s.Id,
                    Grades = gradeValue,          // matches spec name
                    GradeDate = DateTime.Now     // simple: use now
                });
            }

            students.Add(s);
        }

        // Pick a student
        Console.Write("\nEnter the Student ID to analyze: ");
        int chosenId = int.Parse(Console.ReadLine()!);
        var chosen = students.FirstOrDefault(st => st.Id == chosenId);

        if (chosen == null)
        {
            Console.WriteLine("Student not found.");
            return;
        }

        // Calculations
        double total = chosen.Total();
        double avg = chosen.Average();
        double gpa = chosen.GpaOn4ScaleLinear(); // (avg/100)*4.0
        double percentile = ComputePercentile(students, chosen);

        // Output
        Console.WriteLine("\n--- Summary ---");
        Console.WriteLine($"Name: {chosen.FullName}");
        Console.WriteLine($"ID: {chosen.Id}");
        Console.WriteLine($"Other Info: {chosen.OtherInfo}");
        Console.WriteLine($"# of Grades: {chosen.Grades.Count}");
        Console.WriteLine($"Total of all Grades: {total:F2}");
        Console.WriteLine($"Average: {avg:F2}%");
        Console.WriteLine($"GPA (0–4.00): {gpa:F2}");
        Console.WriteLine($"Class Percentile: {percentile:F1}th");
    }

    // Inclusive percentile by average: 100 * (# with avg <= chosenAvg) / N
    private static double ComputePercentile(List<Student> students, Student chosen)
    {
        if (students.Count == 0) return 0;
        double chosenAvg = chosen.Average();
        int le = students.Count(s => s.Average() <= chosenAvg);
        return 100.0 * le / students.Count;
    }
}


public class Student
{
    public int Id { get; set; }                // OBJECT Student: ID
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string OtherInfo { get; set; } = ""; // “other student info”
    public List<Grade> Grades { get; } = new List<Grade>();

    public string FullName => $"{FirstName} {LastName}".Trim();

    public double Total() => Grades.Sum(g => g.Grades);
    public double Average() => Grades.Count == 0 ? 0.0 : Grades.Average(g => g.Grades);

    // Calcuate GPA
    public double GpaOn4ScaleLinear() => Math.Round((Average() / 100.0) * 4.0, 2);
}

public class Grade
{
    public int GradeId { get; set; }       // OBJECT Grade: GradeId
    public int StudentId { get; set; }     // OBJECT Grade: StudentId
    public double Grades { get; set; }      // OBJECT Grades: Grades (numeric)
    public DateTime GradeDate { get; set; } // OBJECT Grade: GradeDate
}
