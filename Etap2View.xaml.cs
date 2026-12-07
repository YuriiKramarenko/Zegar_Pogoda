
using System;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Zegar_Pogoda;

public partial class Etap2View : UserControl
{
    private readonly OpenMeteoService serwis = new();

    private bool ladowanieListy = false;

    public Etap2View()
    {
        InitializeComponent();

        DispatcherTimer zegar = new()
        {
            Interval = TimeSpan.FromSeconds(1)
        };

        zegar.Tick += (s, e) =>
        {
            txtGodzina.Text = DateTime.Now.ToString("HH:mm:ss");
        };

        txtGodzina.Text = DateTime.Now.ToString("HH:mm:ss");

        zegar.Start();
    }

    // Wyszukiwanie miasta
    private async void BtnSzukaj_Click(object sender, RoutedEventArgs e)
    {
        string nazwa = txtMiasto.Text.Trim();

        if (string.IsNullOrWhiteSpace(nazwa))
        {
            txtKomunikat.Text = "Wpisz nazwę miasta";
            return;
        }

        lstMiasta.ItemsSource = null;
        txtWynik.Text = "";
        txtKomunikat.Text = "Wyszukiwanie miejscowości...";

        try
        {
            var miasta = await serwis.SzukajMiast(nazwa);

            if (miasta.Count == 0)
            {
                txtKomunikat.Text = "Nie znaleziono miasta";
                return;
            }

            ladowanieListy = true;

            lstMiasta.ItemsSource = miasta;

            ladowanieListy = false;

            txtKomunikat.Text = "Wybierz miejscowość z listy.";
        }
        catch (HttpRequestException)
        {
            txtKomunikat.Text = "Brak połączenia z internetem!";
        }
        catch (Exception blad)
        {
            txtKomunikat.Text = "Wystąpił błąd: " + blad.Message;
        }
        finally
        {
            ladowanieListy = false;
        }
    }

    // Wybór miasta z listy
    private async void LstMiasta_SelectionChanged(
        object sender, SelectionChangedEventArgs e)
    {
        if (ladowanieListy)
            return;

        if (lstMiasta.SelectedItem is not Miasto miasto)
            return;

        txtKomunikat.Text = "Pobieranie pogody...";
        txtWynik.Text = "";

        try
        {
            DanePogodowe pogoda = await serwis.PobierzPogode(miasto);

            string opisPogody = pogoda.KodPogody switch
            {
                0 => "Bezchmurnie",
                1 => "Przeważnie słonecznie",
                2 => "Częściowe zachmurzenie",
                3 => "Pochmurno",
                45 or 48 => "Mgła",
                51 or 53 or 55 => "Mżawka",
                56 or 57 => "Marznąca mżawka",
                61 or 63 or 65 => "Deszcz",
                66 or 67 => "Marznący deszcz",
                71 or 73 or 75 => "Opady śniegu",
                77 => "Ziarna śniegu",
                80 or 81 or 82 => "Przelotne opady deszczu",
                85 or 86 => "Przelotne opady śniegu",
                95 => "Burza",
                96 or 99 => "Burza z gradem",
                _ => "Nieznane warunki pogodowe"
            };

            txtWynik.Text =
                $"POGODA: {miasto.Nazwa}\n\n" +
                $"Temperatura: {pogoda.Temperatura.ToString("F1", CultureInfo.GetCultureInfo("pl-PL"))} °C\n" +
                $"Temperatura odczuwalna: {pogoda.Odczuwalna.ToString("F1", CultureInfo.GetCultureInfo("pl-PL"))} °C\n" +
                $"Wilgotność powietrza: {pogoda.Wilgotnosc} %\n" +
                $"Prędkość wiatru: {pogoda.Wiatr.ToString("F1", CultureInfo.GetCultureInfo("pl-PL"))} km/h\n" +
                $"Warunki pogodowe: {opisPogody}";

            txtKomunikat.Text = "Pobrano dane pogodowe.";

            txtPobrano.Text =
                "Ostatnia aktualizacja: " +
                DateTime.Now.ToString("HH:mm:ss");
        }
        catch (HttpRequestException)
        {
            txtKomunikat.Text = "Błąd połączenia z internetem!";
        }
        catch (Exception blad)
        {
            txtKomunikat.Text = "Wystąpił błąd: " + blad.Message;
        }
    }
}
