using DomowyBudzet.Models;
using System.Collections.ObjectModel;
namespace Sledzenie_Wydatkow
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        private ObservableCollection<Wydatek> wydatki =
       new ObservableCollection<Wydatek>();
        public MainPage()
        {
            InitializeComponent();
            WydatkiCollectionView.ItemsSource = wydatki;
        }

        private async void DodajWydatki(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Nazwa.Text))
            {
                await DisplayAlertAsync(
                    "Bład",
                    "Wpisz nazwe wydatku",
                    "OK");
                return;
            }
            if (!decimal.TryParse(Kwota.Text, out decimal kwota))
            {
                await DisplayAlertAsync(
                    "Błąd",
                    "Podaj poprawna kwote",
                    "OK"
                    );
                return;
            }
            if (kwota <= 0)
            {
                await DisplayAlertAsync(

                    "Błąd",
                    "Podaj poprawna kwote",
                    "OK");
                return;
            }
            if (KategoriaPicker.SelectedItem == null)
            {
                await DisplayAlertAsync(
                    "Błąd",
                    "Wybierz kategorię wydatku.",
                    "OK");
                return;
            }
            wydatki.Add(new Wydatek
            {
                Nazwa = Nazwa.Text,
                Kwota = kwota,
                Kategoria = KategoriaPicker.SelectedItem.ToString()
            });

            await DisplayAlertAsync(
                "Sukces",
                "Wydatek został dodany.",
                "OK");

            Nazwa.Text = "";
            Kwota.Text = "";
            KategoriaPicker.SelectedIndex = -1;
        }
    }
    }
