using Internship_3_OOP.Classes;
namespace Internship_3_OOP
{
    static class Data
    {
        public static List<Flight> Flights = new();
        public static List<Passenger> Passengers = new();
        public static List<Plane> Planes = new();
        public static List<Crew> Crews = new();

        public static void Fill()
        {
            Data.Passengers.Add(new Passenger("Luka", "Sicic", new DateOnly(2003, 10, 11), "luka.sicic@gmail.coom", "luka", null));
        }
    }
}
