using System;
using System.Collections.Generic;

namespace StudentResultsProcessingSystem
{
    class Program
    {
        static List<Student> students = new List<Student>();

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                DisplayMenu();

                Console.Write("Choose an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        EnterStudentResults();
                        break;
                    case "2":
                        ViewStudentReport();
                        break;
                    case "3":
                        Console.WriteLine("\nThank you for using the Student Results Processing System.");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option! Please choose 1, 2, or 3.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        static void DisplayMenu()
        {
            Console.WriteLine("===== STUDENT RESULTS PROCESSING SYSTEM =====");
            Console.WriteLine();
            Console.WriteLine("1. Enter Student Results");
            Console.WriteLine("2. View Student Report");
            Console.WriteLine("3. Exit");
            Console.WriteLine("============================================");
        }

        static void EnterStudentResults()
        {
            students.Clear(); // Clear previous data

            Console.Clear();
            Console.WriteLine("=== Entering Results for 3 Students ===\n");

            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"Enter details for Student {i}");
                Console.WriteLine("--------------------------------");

                Student student = new Student();

                Console.Write("Enter full name: ");
                student.FullName = Console.ReadLine();

                Console.Write("Enter student ID: ");
                student.StudentID = Console.ReadLine();

                Console.Write("Enter programme: ");
                student.Programme = Console.ReadLine();

                Console.Write("Enter level: ");
                student.Level = Console.ReadLine();

                Console.WriteLine("\nEnter scores for the 5 courses (0-100):");

                string[] courses = {
                    "Programming with C#",
                    "Database Systems",
                    "Computer Networks",
                    "Web Development",
                    "Mathematics for Computing"
                };

                student.Scores = new double[5];

                for (int j = 0; j < 5; j++)
                {
                    double score;
                    do
                    {
                        Console.Write($"Enter score for {courses[j]}: ");
                        if (double.TryParse(Console.ReadLine(), out score) && score >= 0 && score <= 100)
                        {
                            student.Scores[j] = score;
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid score. Score must be between 0 and 100.");
                        }
                    } while (true);
                }

                students.Add(student);
                Console.WriteLine($"Student {i} details saved successfully!\n");
            }
        }

        static void ViewStudentReport()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No student data available. Please enter student results first.");
                return;
            }

            Console.Clear();
            Console.WriteLine("===== STUDENT RESULTS REPORT =====");

            foreach (var student in students)
            {
                double total = 0;
                foreach (double score in student.Scores)
                    total += score;

                double average = total / 5;

                string grade = GetGrade(average);
                string status = average >= 50 ? "Passed" : "Failed";

                Console.WriteLine("\n------------------------------------------");
                Console.WriteLine($"Student Name : {student.FullName}");
                Console.WriteLine($"Student ID   : {student.StudentID}");
                Console.WriteLine($"Programme    : {student.Programme}");
                Console.WriteLine($"Level        : {student.Level}");
                Console.WriteLine("------------------------------------------");

                string[] courses = {
                    "Programming with C#",
                    "Database Systems",
                    "Computer Networks",
                    "Web Development",
                    "Mathematics for Computing"
                };

                for (int i = 0; i < 5; i++)
                {
                    Console.WriteLine($"{courses[i],-30}: {student.Scores[i],5:F1}");
                }

                Console.WriteLine("------------------------------------------");
                Console.WriteLine($"Total Score    : {total:F1}");
                Console.WriteLine($"Average Score  : {average:F2}");
                Console.WriteLine($"Grade          : {grade}");
                Console.WriteLine($"Status         : {status}");
                Console.WriteLine("==========================================");
            }
        }

        static string GetGrade(double average)
        {
            if (average >= 80) return "A";
            else if (average >= 70) return "B";
            else if (average >= 60) return "C";
            else if (average >= 50) return "D";
            else return "F";
        }
    }

    class Student
    {
        public string FullName { get; set; }
        public string StudentID { get; set; }
        public string Programme { get; set; }
        public string Level { get; set; }
        public double[] Scores { get; set; }
    }
}
