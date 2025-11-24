using Entities;
using System;

namespace ConsoleApp
{
    public class ConsoleMenu
    {
        public int ShowMainMenu()
        {
            Console.WriteLine("\n--- MAIN MENU ---");
            Console.WriteLine("1. Show all students");
            Console.WriteLine("2. Add new student");
            Console.WriteLine("3. Count and list 5th-year students who served in army");
            Console.WriteLine("4. Demonstrate abilities (recite)");
            Console.WriteLine("0. Exit");
            Console.Write("Your choice: ");
            int.TryParse(Console.ReadLine(), out int choice);
            return choice;
        }

        public void DisplayStudents(Student[] students)
        {
            if (students == null || students.Length == 0)
            {
                Console.WriteLine("Student list is empty.");
                return;
            }

            Console.WriteLine("\n--- STUDENTS ---");
            for (int i = 0; i < students.Length; i++)
            {
                var s = students[i];
                Console.WriteLine($"{i + 1}. Name: {s.GetFullName()}, Course: {s.Course}, StudentID: {s.StudentID}, ServedInArmy: {s.ServedInArmy}, MilitaryID: {s.MilitaryID}");
            }
        }

        public Student ReadNewStudentData()
        {           
            while (true)
            {
                try
                {
                    Console.WriteLine("\n--- ADD NEW STUDENT ---");
                    Console.Write("First name: ");
                    string firstName = Console.ReadLine();
                    if (!Student.IsValidName(firstName))
                    {
                        Console.WriteLine("Invalid first name. Use letters only.");
                        continue;
                    }

                    Console.Write("Last name: ");
                    string lastName = Console.ReadLine();
                    if (!Student.IsValidName(lastName))
                    {
                        Console.WriteLine("Invalid last name. Use letters only.");
                        continue;
                    }

                    Console.Write("Course (1-6): ");
                    if (!int.TryParse(Console.ReadLine(), out int course) || course < 1 || course > 6)
                    {
                        Console.WriteLine("Invalid course number.");
                        continue;
                    }

                    Console.Write("Student ID (format: 2 letters + 6 digits, e.g. KB123456): ");
                    string studentId = Console.ReadLine();
                    if (!Student.IsValidStudentID(studentId))
                    {
                        Console.WriteLine("Invalid student ID format.");
                        continue;
                    }

                    Console.Write("Served in army? (y/n): ");
                    string served = Console.ReadLine().Trim().ToLower();
                    bool servedInArmy = served == "y" || served == "yes";

                    string militaryId = "";
                    if (servedInArmy)
                    {
                        Console.Write("Military ID (format: 2 letters dash 6 digits, e.g. MV-123456): ");
                        militaryId = Console.ReadLine();
                        if (!Student.IsValidMilitaryID(militaryId))
                        {
                            Console.WriteLine("Invalid military ID format.");
                            continue;
                        }
                    }

                    return new Student(firstName, lastName, course, studentId, servedInArmy, militaryId);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Input error: {ex.Message}");
                }
            }
        }

        public void DisplayMessage(string message)
        {
            Console.WriteLine(message);
        }
    }
}
