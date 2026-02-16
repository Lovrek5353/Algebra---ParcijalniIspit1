using System;
using System.Collections.Generic;
using System.Text;

namespace Ispit.PaladinicLovro
{
    public class Ucenik
    {
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public DateTime DatumRodjenja { get; set; }
        public double Prosjek { get; set; }

        public int Starost()
        {
            DateTime danas = DateTime.Today;
            int starost = danas.Year - DatumRodjenja.Year;

            if (DatumRodjenja.Date > danas.AddYears(-starost))
                starost--;

            return starost;
        }

        public string IspisProsjeka()
        {
            if (Prosjek >= 1.0 && Prosjek < 1.5)
            {
                return "Nedovoljan";
            }
            else if (Prosjek >= 1.5 && Prosjek < 2.5)
            {
                return "Dovoljan";
            }
            else if (Prosjek >= 2.5 && Prosjek < 3.5)
            {
                return "Dobar";
            }
            else if (Prosjek >= 3.5 && Prosjek < 4.5)
            {
                return "Vrlo dobar";
            }
            else if (Prosjek >= 4.5 && Prosjek <= 5.0)
            {
                return "Odlican";
            }
            else
            {
                return "Neispravan prosjek";
            }
        }
    }
}
