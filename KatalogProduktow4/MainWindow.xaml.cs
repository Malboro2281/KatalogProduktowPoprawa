using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections.ObjectModel;

namespace KatalogProduktow4
{

    public partial class MainWindow : Window
    {
        // kolekcja jako POLE klasy - korzystają z niej konstruktor i wszystkie zdarzenia
        ObservableCollection<Produkt> produkty = new ObservableCollection<Produkt>();
            
        public MainWindow()
        {
            InitializeComponent();
            KategorieComboBox.ItemsSource = new string[] { "Elektronika", "Odzież", "Książki", "Meble" };
            KategorieComboBox.SelectedIndex = 0;

            produkty.Add(new Produkt { Nazwa = "Laptop", Cena = 3500, Ilosc = 5, Kategoria = "Elektronika" });
            produkty.Add(new Produkt { Nazwa = "Koszula", Cena = 120, Ilosc = 10, Kategoria = "Odzież" });
            ListaProduktow.ItemsSource = produkty;

        }
        // Metoda obliczająca wartość zamówienia na podstawie ceny i ilości. Oblicz metoda jest wywoływana po kliknięciu przycisku "Oblicz". Wartość zamówienia jest wyświetlana w kontrolce TextBlock.
        private void Oblicz(object sender, RoutedEventArgs e)
        {



            double cena;
            int ilosc;

            if (!double.TryParse(CenaTextBox.Text, out cena) || cena <= 0)
            {
                WynikTextBlock.Text = "Nieprawidłowa wartość ceny.";
                return;
            }

            if (!int.TryParse(IloscTextBox.Text, out ilosc) || ilosc <= 0)
            {
                WynikTextBlock.Text = "Nieprawidłowa wartość ilości.";
                return;
            }
            string kategoria = KategorieComboBox.SelectedItem as string ?? "brak kategorii";

        }

        private void DodajProdukt(object sender, RoutedEventArgs e)
        {
            
            string nazwa = NazwaTextBox.Text;
            double cena = double.TryParse(CenaTextBox.Text, out double parsedCena) ? parsedCena : 0;
            int ilosc = int.Parse(IloscTextBox.Text);
            string kategoria = KategorieComboBox.SelectedItem as string ?? "brak kategorii";
            produkty.Add(new Produkt { Nazwa = nazwa, Cena = cena, Ilosc = ilosc, Kategoria = kategoria });
            double wartoscZamowienia = cena * ilosc;
            WynikTextBlock.Text = "Wartosc zamowienia: " + wartoscZamowienia;
        }

        // Pobranie wartości ceny i ilości z kontrolek TextBox. Parse konwertuje tekst na typ double i int. Następnie obliczana jest wartość zamówienia poprzez pomnożenie ceny przez ilość. Wynik jest wyświetlany w kontrolce TextBlock.,
        //double cena = double.Parse(CenaTextBox.Text);
        //int ilosc = int.Parse(IloscTextBox.Text);

        //double wynik = cena * ilosc; 
        private void UsunProdukt(object sender, RoutedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is Produkt wybranyProdukt)
            {
                produkty.Remove(wybranyProdukt);
            }
            else
            {
                MessageBox.Show("Nie wybrano produktu do usunięcia.", "Błąd",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
    }
}
