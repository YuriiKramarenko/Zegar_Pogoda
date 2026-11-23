
using System;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Zegar_Pogoda;

public partial class Etap2View : UserControl
{
    private static readonly HttpClient klientHttp = new();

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

    private async void BtnPogoda_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button przycisk || przycisk.Tag is not string adres)
            return;

        przycisk.IsEnabled = false;
        txtWynik.Text = "Pobieranie danych pogodowych...";

        try
        {
            // Pobieranie danych z internetu
            string daneJson = await klientHttp.GetStringAsync(adres);

            // Odczyt danych JSON
            using JsonDocument dokument = JsonDocument.Parse(daneJson);

            // Pobranie aktualnych danych pogodowych
            JsonElement pogoda = dokument.RootElement.GetProperty("current");

            // Odczyt poszczególnych wartości
            double temperatura = pogoda.GetProperty("temperature_2m").GetDouble();
            double odczuwalna = pogoda.GetProperty("apparent_temperature").GetDouble();
            int wilgotnosc = pogoda.GetProperty("relative_humidity_2m").GetInt32();
            double wiatr = pogoda.GetProperty("wind_speed_10m").GetDouble();
            int kodPogody = pogoda.GetProperty("weather_code").GetInt32();

            // Tłumaczenie kodu pogody na język polski
            string opisPogody = kodPogody switch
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

            // Wyświetlenie danych po polsku
            txtWynik.Text =
                "AKTUALNA POGODA\n\n" +
                $"Temperatura: {temperatura} °C\n" +
                $"Temperatura odczuwalna: {odczuwalna} °C\n" +
                $"Wilgotność powietrza: {wilgotnosc} %\n" +
                $"Prędkość wiatru: {wiatr} km/h\n" +
                $"Warunki pogodowe: {opisPogody}";
        }
        catch (HttpRequestException)
        {
            txtWynik.Text = "Błąd połączenia z internetem!";
        }
        catch (JsonException)
        {
            txtWynik.Text = "Błąd odczytu danych pogodowych!";
        }
        catch (Exception blad)
        {
            txtWynik.Text = "Wystąpił błąd: " + blad.Message;
        }
        finally
        {
            przycisk.IsEnabled = true;
        }
    }
}
