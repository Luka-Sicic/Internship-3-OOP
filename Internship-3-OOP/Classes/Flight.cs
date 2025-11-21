namespace Internship_3_OOP.Classes
{
    internal class Flight : Base
    {
        public string To {  get; set; }
        public string From { get; set; }
        public DateTime Arrival { get; set; }
        public DateTime Departure { get; set; }
        public float Distance { get; set; }
        public TimeSpan Duration => Arrival - Departure;
    }
}
