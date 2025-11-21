namespace Internship_3_OOP.Classes
{
    internal class Passenger : Base
    {
        public string FirstName { get; set;}
        public string LastName { get; set;}
        public DateOnly DateOfBirth { get; set;}
        public string Email { get; set;}
        public string Password { get; set;}
        public List<Guid> ReservedFlights { get; set; } 

        public Passenger(string firstName, string lastName, DateOnly dateOfBirth, string email, string password, List<Guid> reservedFlights) : base()
        {
            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            Email = email;
            Password = password;
            ReservedFlights = reservedFlights;
        }
    }
}
