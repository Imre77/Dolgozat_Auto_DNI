using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DNI_AutoDoga
{
    class Auto
    {
        public string marka;
        public string tipus;
        public int gyartasiEv;
        public double uzemFogy;
        public int megtettKm;

        public Auto (string marka, string tipus, int gyartasiEv, double uzemFogy, int megtettKm)
        {
             this.marka = marka;
             this.tipus = tipus;
             this.gyartasiEv = gyartasiEv;
             this.uzemFogy = uzemFogy;
             this.megtettKm = megtettKm; 

        }

        public int eletkor ()
        {
            int aktualisEv = DateTime.Now.Year;
            return aktualisEv - gyartasiEv;
        }

        public double uzemanyagf()
        {
            return (megtettKm / 100.0) * uzemFogy;
        }

        public double atlagfogy ()
        {
            return uzemFogy / 100.0;
        }

        public void adatkiiras()
        {
            Console.WriteLine("Autó adatai: ");
            Console.WriteLine($"Márka: {marka}");
            Console.WriteLine($"Típus: {tipus}");
            Console.WriteLine($"Gyaártási év: {gyartasiEv}");
            Console.WriteLine($"Autó életkor: {eletkor()} év");
            Console.WriteLine($"Fogyasztás L/100km: {uzemFogy}");
            Console.WriteLine($"Megtett kilóméter: {megtettKm}");
            

            
            Console.WriteLine($"Összesen felhasznált üzemanyag: {uzemFogy} liter");
            Console.WriteLine($"Átlagos fogyasztása 1 km-re: {atlagfogy()} Liter/megtettKm  ");
        }
    }
}
