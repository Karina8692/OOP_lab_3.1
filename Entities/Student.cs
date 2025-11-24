using System;
using System.Text.RegularExpressions;

namespace Entities
{
    public class Student : Person, IRecitable
    {
        public int Course { get; private set; }            
        public string StudentID { get; private set; }     
        public bool ServedInArmy { get; private set; }    
        public string MilitaryID { get; private set; }   
        public string UniqueNameForFile { get; private set; }

        public Student(string firstName, string lastName, int course, string studentId, bool servedInArmy, string militaryId = "")
            : base(firstName, lastName)
        {
            Course = course;
            StudentID = studentId;
            ServedInArmy = servedInArmy;
            MilitaryID = militaryId;
            UniqueNameForFile = (firstName + lastName).Replace(" ", "");
        }

        public string Study()
        {
            return $"Student {GetFullName()} is studying in course {Course}.";
        }

        public string RecitePoem()
        {
            return $"Student {GetFullName()} recites a poem.";
        }

        public override string GetFullName()
        {
            return $"{FirstName} {LastName}";
        }

        public static bool IsValidName(string name)
        {
            return Regex.IsMatch(name ?? "", @"^[A-Za-z'-]{1,50}$");
        }

        public static bool IsValidStudentID(string id)
        {
            return Regex.IsMatch(id ?? "", @"^[A-Za-z]{2}\d{6}$");
        }

        public static bool IsValidMilitaryID(string id)
        {
            return Regex.IsMatch(id ?? "", @"^[A-Za-z]{2}-\d{6}$");
        }
    }
}
