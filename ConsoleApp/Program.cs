using System;
namespace SmartResultPredictionSystem
{
    class ConsoleProgram
    {
        public static void Run()
        {
            Console.WriteLine("=== SMART STUDENT RESULT PREDICTION SYSTEM (CONSOLE) ===\n");
            Console.Write("Enter student name: ");
            string name = Console.ReadLine();
            Console.Write("Enter age: ");
            int age = int.Parse(Console.ReadLine());
            Console.Write("Enter student ID: ");
            string id = Console.ReadLine();
            Console.Write("Enter marks obtained: ");
            int marks = int.Parse(Console.ReadLine());
            Console.Write("Enter total marks: ");
            int total = int.Parse(Console.ReadLine());
            try
            {
                Student student = new Student(name, age, id, marks, total);
                Console.WriteLine("\n" + student.GetResultSummary());
                Console.WriteLine("\n" + student.GetInfo());
                Student.AllStudents.Add(student);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
