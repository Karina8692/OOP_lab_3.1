namespace Entities
{
    public class Lawyer : Person, IRecitable
    {
        public string Firm { get; private set; }

        public Lawyer(string firstName, string lastName, string firm)
            : base(firstName, lastName)
        {
            Firm = firm;
        }

        public string Defend()
        {
            return $"Lawyer {GetFullName()} works at {Firm}.";
        }

        public string RecitePoem()
        {
            return $"Lawyer {GetFullName()} recites a poem.";
        }

        public override string GetFullName()
        {
            return $"{FirstName} {LastName}";
        }
    }
}
