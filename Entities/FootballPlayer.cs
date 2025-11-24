namespace Entities
{
    public class FootballPlayer : Person, IRecitable
    {
        public string Team { get; private set; }

        public FootballPlayer(string firstName, string lastName, string team)
            : base(firstName, lastName)
        {
            Team = team;
        }

        public string Play()
        {
            return $"Football player {GetFullName()} plays for {Team}.";
        }

        public string RecitePoem()
        {
            return $"Football player {GetFullName()} recites a poem.";
        }

        public override string GetFullName()
        {
            return $"{FirstName} {LastName}";
        }
    }
}
