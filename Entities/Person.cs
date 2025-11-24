using System;

namespace Entities
{
    public abstract class Person
    {
        public string FirstName { get; protected set; }
        public string LastName { get; protected set; }

        protected Person(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        public abstract string GetFullName();
    }
}
