using System.Text.RegularExpressions;

namespace Internship_3_OOP
{
    static class Helper
    {
        public static string ReadNonEmpty(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
                Console.WriteLine("Neispravan unos, pokušajte ponovno.");
            }
        }

        public static string ReadEmail(string prompt)
        {
            var rx = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            while (true)
            {
                var s = ReadNonEmpty(prompt);
                if (rx.IsMatch(s)) return s;
                Console.WriteLine("Neispravan email, pokušajte ponovno.");
            }
        }

        public static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (DateTime.TryParse(Console.ReadLine(), out DateTime dt)) return dt;
                Console.WriteLine("Neispravan datum/vrijeme, format npr. 2025-11-22 15:00");
            }
        }

        public static DateOnly ReadDateOnly(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (DateOnly.TryParse(Console.ReadLine(), out DateOnly dt)) return dt;
                Console.WriteLine("Neispravan datum/vrijeme, format npr. 2025-11-22");
            }
        }
        public static bool Confirm(string prompt)
        {
            Console.Write($"{prompt} (y/n): ");
            var ans = Console.ReadLine();
            return ans?.Trim().ToLower() == "y";
        }
    }
}
