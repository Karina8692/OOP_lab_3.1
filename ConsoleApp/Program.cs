using DataAccess;
using Entities;
using System;

namespace ConsoleApp
{
    internal class Program
    {
        private const string FilePath = "data.txt";

        private static readonly FileRepository _repository = new FileRepository();
        private static readonly ConsoleMenu _menu = new ConsoleMenu();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Student[] students = _repository.ReadStudents(FilePath);
            if (students.Length < 6)
            {
                students = CreateSeedStudents();
                _repository.WriteStudents(FilePath, students);
            }

            bool running = true;
            while (running)
            {
                int choice = _menu.ShowMainMenu();
                switch (choice)
                {
                    case 1:
                        students = _repository.ReadStudents(FilePath);
                        _menu.DisplayStudents(students);
                        break;
                    case 2:
                        var newStudent = _menu.ReadNewStudentData();
                        students = AddStudentToArray(students, newStudent);
                        _repository.WriteStudents(FilePath, students);
                        _menu.DisplayMessage("Student added and saved to file.");
                        break;
                    case 3:
                        students = _repository.ReadStudents(FilePath);
                        var found = FindFifthYearServed(students);
                        _menu.DisplayMessage($"\nFound {found.Length} fifth-year student(s) who served in the army.");
                        _menu.DisplayStudents(found);
                        break;
                    case 4:
                        DemonstrateReciting();
                        break;
                    case 0:
                        running = false;
                        break;
                    default:
                        _menu.DisplayMessage("Unknown command.");
                        break;
                }
            }
        }

        private static Student[] CreateSeedStudents()
        {
            Student[] seed = new Student[6];
            seed[0] = new Student("Ivan", "Petrov", 5, "KB000001", true, "MV-100001");
            seed[1] = new Student("Alex", "Smith", 3, "KB000002", false, "");
            seed[2] = new Student("Mark", "Johnson", 5, "KB000003", true, "MV-100003");
            seed[3] = new Student("Olga", "Kovalenko", 2, "KB000004", false, "");
            seed[4] = new Student("Anna", "Brown", 5, "KB000005", false, "");
            seed[5] = new Student("Peter", "Williams", 1, "KB000006", true, "MV-100006");
            return seed;
        }

        private static Student[] AddStudentToArray(Student[] original, Student newStudent)
        {
            if (original == null)
                original = new Student[0];

            Student[] newArray = new Student[original.Length + 1];
            for (int i = 0; i < original.Length; i++)
                newArray[i] = original[i];
            newArray[original.Length] = newStudent;
            return newArray;
        }

        private static Student[] FindFifthYearServed(Student[] students)
        {
            if (students == null) return new Student[0];

            int count = 0;
            foreach (var s in students)
            {
                if (s.Course == 5 && s.ServedInArmy) count++;
            }

            if (count == 0) return new Student[0];

            Student[] res = new Student[count];
            int idx = 0;
            foreach (var s in students)
            {
                if (s.Course == 5 && s.ServedInArmy)
                {
                    res[idx] = s;
                    idx++;
                }
            }
            return res;
        }

        private static void DemonstrateReciting()
        {
            IRecitable[] reciters = new IRecitable[]
            {
                new Student("Tetiana", "Petrenko", 2, "KB000007", false, ""),
                new FootballPlayer("Ivan", "Ivanov", "Red FC"),
                new Lawyer("Olha", "Shevchenko", "LawFirm LLC")
            };

            Console.WriteLine("\n--- ABILITIES: RECITING ---");
            for (int i = 0; i < reciters.Length; i++)
            {
                Console.WriteLine(reciters[i].RecitePoem());
            }
        }
    }
}
