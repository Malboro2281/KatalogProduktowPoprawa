using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KatalogProduktow4
{
    public class Produkt
    {
        // mozna czytac i zapisywac wartosci do pola Nazwa, Cena, Ilosc, Kategoria puste nawiasy zeby bylo pusto a nie null
        public string Nazwa { get; set; } = "";
        private double cena;
        public double Cena
        {
            get { return cena; }
            set { cena = value < 0 ? 0 : value; }
        }
        public int Ilosc { get; set; }
        public string Kategoria { get; set; } = "";

        public double WartoscMagazynu
        {
            get { return Cena * Ilosc; }
        }
        // metoda zwracająca string z informacjami o produkcie wszystko w {} zamienia na wartosci zmiennych 
        //public override string ToString()
        //{
        //    return $"{Nazwa} ({Kategoria}): {Cena:F2} zł, ilość: {Ilosc}";
        //}
    }
}
