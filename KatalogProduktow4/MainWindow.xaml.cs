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
        // kolekcja jako publiczna wlasciwosc powiadawionca o dodaniu i usuwaniu
        public ObservableCollection<Produkt> produkty { get; set; } = new ObservableCollection<Produkt>();

        public MainWindow()
        {
            InitializeComponent();
            KategorieComboBox.ItemsSource = new string[] { "Elektronika", "Odzież", "Książki", "Meble" };
            KategorieComboBox.SelectedIndex = 0;

            produkty.Add(new Produkt { Nazwa = "Laptop", Cena = 3500, Ilosc = 5, Kategoria = "Elektronika" });
            produkty.Add(new Produkt { Nazwa = "Koszula", Cena = 120, Ilosc = 10, Kategoria = "Odzież" });
            // Binding szuka wlasciwosci w tym  oknie i ustawia ja jako zrodlo danych dla ListBox
            DataContext = this;

        }
        // Metoda obliczająca wartość zamówienia
        private void Oblicz(object sender, RoutedEventArgs e)
        {
            double cena;
            int ilosc;

            if (!double.TryParse(CenaTextBox.Text, out cena) || cena < 0)
            {
                WynikTextBlock.Text = "Nieprawidłowa wartość ceny.";
                return;
            }

            if (!int.TryParse(IloscTextBox.Text, out ilosc) || ilosc < 0)
            {
                WynikTextBlock.Text = "Nieprawidłowa wartość ilości.";
                return;
            }

            // Bierze wartość z ComboBox i przypisuje ją do zmiennej kategoria. Jesli po lewej null to pokazuje to co napis po prawej
            string kategoria = KategorieComboBox.SelectedItem as string ?? "brak kategorii";
            double wartoscZamowienia = cena * ilosc;
            if (PromocjaCheckBox.IsChecked == true)
            {
                wartoscZamowienia *= 0.9;
            }

            WynikTextBlock.Text = $"{NazwaTextBox.Text} ({kategoria}): {wartoscZamowienia:F2} zł";
        }



        private void DodajProdukt(object sender, RoutedEventArgs e)
        {

            string nazwa = NazwaTextBox.Text;
            if (!double.TryParse(CenaTextBox.Text, out double cena) || cena < 0)
            {
                MessageBox.Show("Niepoprawna wartość ceny.", "Błąd",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(IloscTextBox.Text, out int ilosc) || ilosc < 0)
            {
                MessageBox.Show("Niepoprawna wartość ilości.", "Błąd",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string kategoria = KategorieComboBox.SelectedItem as string ?? "brak kategorii";

            // po lewej wlasciwosci z klasy Produkt a po prawej zmienna z metody DodajProdukt

            produkty.Add(new Produkt { Nazwa = nazwa, Cena = cena, Ilosc = ilosc, Kategoria = kategoria });
        }


        // Pobranie wartości ceny i ilości z kontrolek TextBox. Parse konwertuje tekst na typ double i int. Następnie obliczana jest wartość zamówienia poprzez pomnożenie ceny przez ilość. Wynik jest wyświetlany w kontrolce TextBlock.,
        //double cena = double.Parse(CenaTextBox.Text);
        //int ilosc = int.Parse(IloscTextBox.Text);

        //double wynik = cena * ilosc; 
        private void PokazZaznaczony(object sender, SelectionChangedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is not Produkt p) return;

            NazwaTextBox.Text = p.Nazwa;
            CenaTextBox.Text = p.Cena.ToString("F2");
            IloscTextBox.Text = p.Ilosc.ToString();
        }

        private void Zapisz(object sender, RoutedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is not Produkt p)
            {
                WynikTextBlock.Text = "Nie wybrano produktu do zapisania";
                return;
            }

            if (!double.TryParse(CenaTextBox.Text, out double cena) || cena < 0)
            {
                WynikTextBlock.Text = "Niepoprawna wartość ceny";
                return;
            }

            if (!int.TryParse(IloscTextBox.Text, out int ilosc) || ilosc < 0)
            {
                WynikTextBlock.Text = "Niepoprawna wartość ilości";
                return;
            }

            p.Nazwa = NazwaTextBox.Text;
            p.Cena = cena;
            p.Ilosc = ilosc;
            WynikTextBlock.Text = $"Zapisano zmiany dla produktu: {p.Nazwa}";
        }

        private void UsunProdukt(object sender, RoutedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is Produkt wybranyProdukt)
            {
                MessageBoxResult wynik = MessageBox.Show(
                    $"Czy na pewno chcesz usunąć produkt: {wybranyProdukt.Nazwa}?",
                    "Potwierdzenie", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (wynik == MessageBoxResult.Yes)
                {
                    produkty.Remove(wybranyProdukt);
                }
            }
            else
            {
                MessageBox.Show("Nie wybrano produktu do usunięcia.", "Błąd",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    
    }
}
