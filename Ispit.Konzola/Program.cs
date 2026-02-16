using Ispit.PaladinicLovro;

namespace Ispit.Konzola
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Ucenik> ucenici = new List<Ucenik>();

            for (int i = 0; i < 3; i++)
            {
                Ucenik ucenik = new Ucenik();
                Console.WriteLine($"Unos podataka za {i + 1}. ucenika ");

                Console.Write("Ime: ");
                string tempIme = Console.ReadLine();
                while (string.IsNullOrWhiteSpace(tempIme))
                {
                    Console.Write("Ime ne smije biti prazno. Pokusajte ponovno: ");
                    tempIme = Console.ReadLine();
                }
                ucenik.Ime = tempIme;

                
                Console.Write("Prezime: ");
                string tempPrezime = Console.ReadLine();
                while (string.IsNullOrWhiteSpace(tempPrezime))
                {
                    Console.Write("Prezime ne smije biti prazno. Pokusajte ponovno: ");
                    tempPrezime = Console.ReadLine();
                }
                ucenik.Prezime = tempPrezime;

                
                DateTime datum;
                Console.Write("Datum rodenja (yyyy-mm-dd): ");
                while (!DateTime.TryParse(Console.ReadLine(), out datum))
                {
                    Console.Write("Neispravan format datuma. Pokusajte ponovno: ");
                }
                ucenik.DatumRodjenja = datum;

                
                double prosjek;
                Console.Write("Prosjek (1,0 - 5,0): ");
                while (!double.TryParse(Console.ReadLine(), out prosjek) || prosjek < 1.0 || prosjek > 5.0)
                {
                    Console.Write("Unesite brojcanu vrijednost između 1 i 5: ");
                }
                ucenik.Prosjek = prosjek;

                ucenici.Add(ucenik);
                Console.WriteLine();
            }

            
            Console.WriteLine("Ispis ucenika");
            foreach (var u in ucenici)
            {
                Console.WriteLine($"{u.Ime} {u.Prezime}, Starost: {u.Starost()}, Ocjena: {u.IspisProsjeka()}");
            }
        }
    }
}
