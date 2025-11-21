namespace Internship_3_OOP.Classes
{
    internal class Plane : Base
    {
        public string PlaneName { get; set; }
        public DateOnly ManufactureDate { get; set; }
        public bool VipAvailable { get; set; }
        public bool StandardAvailable { get; set; }
        public bool BuisnessAvailable { get; set; }
        public int NumOfVipSeats { get; set; }
        public int NumOfBuisnessSeats { get; set; }
        public int NumOfStandardSeats { get; set; }

    }
}
