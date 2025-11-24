using Entities;
using System;
using System.IO;
using System.Text;

namespace DataAccess
{
    public class FileRepository
    {
        public void WriteStudents(string filePath, Student[] students)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                for (int i = 0; i < students.Length; i++)
                {
                    var s = students[i];
                    writer.WriteLine($"Student {s.UniqueNameForFile}");
                    writer.WriteLine("{");
                    writer.WriteLine($"  \"firstname\": \"{s.FirstName}\",");
                    writer.WriteLine($"  \"lastname\": \"{s.LastName}\",");
                    writer.WriteLine($"  \"course\": \"{s.Course}\",");
                    writer.WriteLine($"  \"studentId\": \"{s.StudentID}\",");
                    writer.WriteLine($"  \"servedInArmy\": \"{(s.ServedInArmy ? "true" : "false")}\",");
                    writer.WriteLine($"  \"militaryId\": \"{s.MilitaryID}\"");
                    writer.WriteLine("};");
                }
            }
        }

        public Student[] ReadStudents(string filePath)
        {
            if (!File.Exists(filePath))
                return new Student[0];

            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

            int studentCount = 0;
            foreach (string ln in lines)
                if (ln.Trim().StartsWith("Student "))
                    studentCount++;

            if (studentCount == 0)
                return new Student[0];

            Student[] result = new Student[studentCount];

            int currentIndex = -1;
            string firstName = "", lastName = "", studentId = "", militaryId = "";
            int course = 0;
            bool servedInArmy = false;

            foreach (string ln in lines)
            {
                string line = ln.Trim();

                if (line.StartsWith("Student "))
                {
                    currentIndex++;
                    firstName = lastName = studentId = militaryId = "";
                    course = 0;
                    servedInArmy = false;
                }
                else if (line.StartsWith("\"firstname\""))
                {
                    firstName = ParseValue(line);
                }
                else if (line.StartsWith("\"lastname\""))
                {
                    lastName = ParseValue(line);
                }
                else if (line.StartsWith("\"course\""))
                {
                    int.TryParse(ParseValue(line), out course);
                }
                else if (line.StartsWith("\"studentId\""))
                {
                    studentId = ParseValue(line);
                }
                else if (line.StartsWith("\"servedInArmy\""))
                {
                    var v = ParseValue(line).ToLower();
                    servedInArmy = v == "true" || v == "1";
                }
                else if (line.StartsWith("\"militaryId\""))
                {
                    militaryId = ParseValue(line);
                }
                else if (line == "};")
                {
                    result[currentIndex] = new Student(firstName, lastName, course, studentId, servedInArmy, militaryId);
                }
            }

            return result;
        }

        private string ParseValue(string line)
        {
            int colon = line.IndexOf(':');
            if (colon < 0) return "";
            string val = line.Substring(colon + 1).Trim();
            val = val.Trim(',').Trim();
            val = val.Trim('"');
            return val;
        }
    }
}
