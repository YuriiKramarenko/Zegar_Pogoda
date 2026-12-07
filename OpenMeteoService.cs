
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Zegar_Pogoda;

public class Miasto
{
    public string Nazwa { get; set; } = "";
    public string Region { get; set; } = "";
    public string Kraj { get; set; } = "";
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public override string ToString()
    {
        return $"{Nazwa}, {Region}, {Kraj}";
    }
}

public class DanePogodowe
{
    public double Temperatura { get; set; }
    public double Odczuwalna { get; set; }
    public int Wilgotnosc { get; set; }
    public double Wiatr { get; set; }
    public int KodPogody { get; set; }
}

public class OpenMeteoService
{
    private static readonly HttpClient klientHttp = new();

    public async Task<List<Miasto>> SzukajMiast(string nazwa)
    {
        string adres =
            "https://geocoding-api.open-meteo.com/v1/search?" +
            $"name={Uri.EscapeDataString(nazwa)}" +
            "&count=5&language=pl&format=json";

        string json = await klientHttp.GetStringAsync(adres);

        using JsonDocument dokument = JsonDocument.Parse(json);

        List<Miasto> miasta = new();

        if (!dokument.RootElement.TryGetProperty("results", out JsonElement wyniki))
            return miasta;

        foreach (JsonElement wynik in wyniki.EnumerateArray())
        {
            string nazwaMiasta = wynik.GetProperty("name").GetString() ?? "";

            string region = wynik.TryGetProperty("admin1", out JsonElement r)
                ? r.GetString() ?? ""
                : "";

            string kraj = wynik.TryGetProperty("country", out JsonElement k)
                ? k.GetString() ?? ""
                : "";

            double latitude = wynik.GetProperty("latitude").GetDouble();
            double longitude = wynik.GetProperty("longitude").GetDouble();

            miasta.Add(new Miasto
            {
                Nazwa = nazwaMiasta,
                Region = region,
                Kraj = kraj,
                Latitude = latitude,
                Longitude = longitude
            });
        }

        return miasta;
    }

    public async Task<DanePogodowe> PobierzPogode(Miasto miasto)
    {
        string szerokosc = miasto.Latitude.ToString(CultureInfo.InvariantCulture);
        string dlugosc = miasto.Longitude.ToString(CultureInfo.InvariantCulture);

        string adres =
            "https://api.open-meteo.com/v1/forecast?" +
            $"latitude={szerokosc}&longitude={dlugosc}" +
            "&current=temperature_2m,apparent_temperature," +
            "relative_humidity_2m,wind_speed_10m,weather_code" +
            "&timezone=auto";

        string json = await klientHttp.GetStringAsync(adres);

        using JsonDocument dokument = JsonDocument.Parse(json);

        JsonElement pogoda =
            dokument.RootElement.GetProperty("current");

        return new DanePogodowe
        {
            Temperatura = pogoda.GetProperty("temperature_2m").GetDouble(),
            Odczuwalna = pogoda.GetProperty("apparent_temperature").GetDouble(),
            Wilgotnosc = pogoda.GetProperty("relative_humidity_2m").GetInt32(),
            Wiatr = pogoda.GetProperty("wind_speed_10m").GetDouble(),
            KodPogody = pogoda.GetProperty("weather_code").GetInt32()
        };
    }
}
