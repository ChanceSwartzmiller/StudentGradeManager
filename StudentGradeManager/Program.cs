using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentGradeManager
{
    class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, int> students = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            Console.WriteLine("=== Student Grade Manager ===");
            Console.WriteLine("Enter student information below.");
            Console.WriteLine("Type 'done' for the student name when finished.\n");

            while (true)
            {
                try
                {
                    string name = GetStudentName();
                    if (name.Equals("done", StringComparison.OrdinalIgnoreCase))
                    {
                        break;
                    }

                    int grade = GetStudentGrade();

                    if (students.ContainsKey(name))
                    {
                        students[name] = grade;
                        Console.WriteLine($"Updated {name} with grade {grade}.\n");
                    }
                    else
                    {
                        students.Add(name, grade);
                        Console.WriteLine($"Added {name} with grade {grade}.\n");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected error: {ex.Message}");
                    Console.WriteLine("Please try again.\n");
                }
                finally
                {
                    Console.WriteLine("Ready for next entry.\n");
                }
            }

            DisplayResults(students);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static string GetStudentName()
        {
            while (true)
            {
                Console.Write("Enter student name: ");
                string input = Console.ReadLine();

                if (input == null)
                {
                    Console.WriteLine("Input cannot be null. Please try again.");
                    continue;
                }

                input = input.Trim();

                if (input.Equals("done", StringComparison.OrdinalIgnoreCase))
                {
                    return input;
                }

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Name cannot be empty. Please enter a valid student name.");
                    continue;
                }

                return input;
            }
        }

        static int GetStudentGrade()
        {
            while (true)
            {
                try
                {
                    Console.Write("Enter grade (0-100): ");
                    string inputGrade = Console.ReadLine();

                    if (!int.TryParse(inputGrade, out int grade))
                    {
                        Console.WriteLine("Invalid grade. Please enter a whole number between 0 and 100.");
                        continue;
                    }

                    if (grade < 0 || grade > 100)
                    {
                        Console.WriteLine("Grade must be between 0 and 100.");
                        continue;
                    }

                    return grade;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please enter a valid number.");
                }
            }
        }

        static void DisplayResults(Dictionary<string, int> students)
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No student data entered.");
                return;
            }

            Console.WriteLine("\nStudent Grades:");
            Console.WriteLine(new string('-', 30));

            foreach (var student in students)
            {
                Console.WriteLine($"{student.Key}: {student.Value} ({GetLetterGrade(student.Value)})");
            }

            double average = students.Values.Average();
            int highest = students.Values.Max();
            int lowest = students.Values.Min();

            Console.WriteLine();
            Console.WriteLine($"Average Grade: {average:F2}");
            Console.WriteLine($"Highest Grade: {highest}");
            Console.WriteLine($"Lowest Grade: {lowest}");
        }

        static string GetLetterGrade(int grade)
        {
            if (grade >= 90) return "A";
            if (grade >= 80) return "B";
            if (grade >= 70) return "C";
            if (grade >= 60) return "D";
            return "F";
        }
    }
}
