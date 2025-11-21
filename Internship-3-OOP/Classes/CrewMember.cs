using Internship_3_OOP.Enums;

namespace Internship_3_OOP.Classes
{
    internal class CrewMember : Base
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public CrewPosition CrewPosition { get; set; }
    }
}
