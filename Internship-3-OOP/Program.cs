using Internship_3_OOP.Classes;
using System.Numerics;

namespace Internship_3_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Data.Fill();
            while (true)
            {
                Console.WriteLine("1 - Putnici");
                Console.WriteLine("2 - Letovi");
                Console.WriteLine("3 - Avioni");
                Console.WriteLine("4 - Posada");
                Console.WriteLine("0 - Izlaz iz aplikacije");

                if (int.TryParse(Console.ReadLine(), out int value))
                {
                    if (value == 0) break;

                    switch (value)
                    {
                        case 1:
                            Console.Clear();
                            PassengerMenu();
                            break;
                        default:
                            Console.WriteLine("Neispravan unos");
                            break;
                    }
                }
                else Console.WriteLine("Neispravan unos");
            }

        }

        static void PassengerMenu()
        {
            while (true)
            {
                Console.WriteLine("1 - Registracija");
                Console.WriteLine("2 - Prijava");
                Console.WriteLine("0 - Izlaz");

                if (int.TryParse(Console.ReadLine(), out int value))
                {
                    if (value == 0)
                    {
                        Console.Clear();
                        break;
                    }

                    switch (value)
                    {
                        case 1:
                            Console.Clear();
                            Registration();
                            break;
                        case 2:
                            Login();
                            break;
                        default:
                            Console.WriteLine("Neispravan unos");
                            break;
                    }
                }
                else Console.WriteLine("Neispravan unos");
                Console.Clear();
            }
        }

        static void Registration()
        {
            var firstName = Helper.ReadNonEmpty("Ime: ");
            var lastName = Helper.ReadNonEmpty("Prezime: ");
            var email = Helper.ReadEmail("Email: ");
            string password;
            while (true)
            {
                var a = Helper.ReadNonEmpty("Lozinka: ");
                var b = Helper.ReadNonEmpty("Ponovi lozinku: ");
                if (a != b) Console.WriteLine("Lozinke se ne podudaraju!");
                else
                {
                    password = a;
                    break;
                }
            }
            var dob = Helper.ReadDateOnly("Datum rođenja: ");
            if (Helper.Confirm("Registriraj putnika"))
            {
                Data.Passengers.Add(new Classes.Passenger(firstName,lastName,dob,email,password,null));
                Console.Clear();
            }
            else Console.WriteLine("Poništeno");
            Console.Clear();
            
        }

        static void Login()
        {
            Console.Clear();
            while (true)
            {
                Console.WriteLine("Email: ");
                var mail = Console.ReadLine();
                bool valid = false;
                foreach(var x in Data.Passengers)
                {
                    if(x.Email == mail)
                    {
                        valid = true;
                        break;
                    } 
                }
                if (!valid) 
                {
                    Console.WriteLine("Email ne postoji u sustavu!");
                    continue;
                }
                Console.WriteLine("Lozinka: ");
                var password = Console.ReadLine();
                var user = Data.Passengers.FirstOrDefault(x => x.Email == mail);
                if (user.Password != password)
                {
                    Console.WriteLine("Pogrešna lozinka!");
                    continue;
                }
                else Console.WriteLine("YAY");
            }
        }
    }
}
