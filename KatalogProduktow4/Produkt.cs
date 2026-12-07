using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace KatalogProduktow4
{
    //dodalem interfejs INotifyPropertyChanged zeby powiadamiac WPF o zmianach wlasciwosci klasy Produkt
    public class Produkt : INotifyPropertyChanged
    {
        // mozna czytac i zapisywac wartosci do pola Nazwa, Cena, Ilosc, Kategoria puste nawiasy zeby bylo pusto a nie null
        private string nazwa = "";
        public string Nazwa
        {
            get { return nazwa; }
            set { nazwa = value; Zmiana(nameof(Nazwa)); }
        }
        private double cena;
        public double Cena
        {
            get { return cena; }
            set
            {
                cena = value < 0 ? 0 : value;
                Zmiana(nameof(Cena));
                Zmiana(nameof(WartoscMagazynu));
            }
        }
        private int ilosc;
        public int Ilosc
        {
            get { return ilosc; }
            set
            {
                ilosc = value < 0 ? 0 : value;
                Zmiana(nameof(Ilosc));
                Zmiana(nameof(WartoscMagazynu));
            }
        }
        public string Kategoria { get; set; } = "";

        public double WartoscMagazynu
        {
            get { return Cena * Ilosc; }
        }
        // wydarzenie na ktore podpisuje sie WPF i w momencie zmiany wartosci wlasciwosci wywola sie metoda Zmiana ktora powiadomi WPF ze zmienila sie wartosc wlasciwosci i trzeba odswiezyc widok
        public event PropertyChangedEventHandler PropertyChanged;

        // wlasciowosc o takie nazwie sie zmienila i powiadamia WPF ze trzeba odswiezyc widok tylko jesli ktos jest podpisany na to wydarzenie PropertyChanged
        private void Zmiana(string nazwaWlasciwosci)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nazwaWlasciwosci));
        }



        // metoda zwracająca string z informacjami o produkcie wszystko w {} zamienia na wartosci zmiennych 
        //public override string ToString()
        //{
        //    return $"{Nazwa} ({Kategoria}): {Cena:F2} zł, ilość: {Ilosc}";
        //}
    }
}
