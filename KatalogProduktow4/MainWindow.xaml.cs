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

namespace KatalogProduktow4
{

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            KategorieComboBox.ItemsSource = new string[] { "Elektronika", "Odzież", "Książki", "Meble" };
            KategorieComboBox.SelectedIndex = 0;
        }
        // Metoda obliczająca wartość zamówienia na podstawie ceny i ilości. Oblicz metoda jest wywoływana po kliknięciu przycisku "Oblicz". Wartość zamówienia jest wyświetlana w kontrolce TextBlock.
        private void Oblicz(object sender, RoutedEventArgs e)
        {



            double cena;
            int ilosc;

            if (!double.TryParse(CenaTextBox.Text, out cena))
            {
                WynikTextBlock.Text = "Nieprawidłowa wartość ceny.";
                return;
            }

            if (!int.TryParse(IloscTextBox.Text, out ilosc))
            {
                WynikTextBlock.Text = "Nieprawidłowa wartość ilości.";
                return;
            }

            if (cena <= 0 || ilosc <= 0)
            {
                WynikTextBlock.Text = "Cena i ilość muszą być większe od 0";
                return;
            }
            
            // Pobranie wartości ceny i ilości z kontrolek TextBox. Parse konwertuje tekst na typ double i int. Następnie obliczana jest wartość zamówienia poprzez pomnożenie ceny przez ilość. Wynik jest wyświetlany w kontrolce TextBlock.,
            //double cena = double.Parse(CenaTextBox.Text);
            //int ilosc = int.Parse(IloscTextBox.Text);

            //double wynik = cena * ilosc; 
            
            double wartoscZamowienia = cena * ilosc;
            WynikTextBlock.Text = "Wartosc zamowienia: " + wartoscZamowienia;
        }
    }
}
