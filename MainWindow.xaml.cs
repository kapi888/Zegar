using System.Diagnostics;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Zegar
{
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer czasomierz;
        private readonly CultureInfo Polska = new CultureInfo("pl-PL");

        private static readonly HttpClient httpClient = new HttpClient();
        private int licznikPobran = 0;

        public MainWindow()
        {
            InitializeComponent();

            OdswiezCzas();

            czasomierz = new DispatcherTimer();
            czasomierz.Interval = TimeSpan.FromSeconds(1);
            czasomierz.Tick += Czasomierz_Tykniecie;
            czasomierz.Start();
        }

        private void Czasomierz_Tykniecie(object? sender, EventArgs e)
        {
            OdswiezCzas();
        }

        private void OdswiezCzas()
        {
            DateTime teraz = DateTime.Now;

            TekstGodzina.Text = teraz.ToString("HH:mm:ss");
            TekstData.Text = teraz.ToString("dddd d MMMM yyyy", Polska);
        }

        private async void BtnPogoda_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button przycisk && przycisk.Tag is string url)
            {
                try
                {
                    TekstWynik.Text = "Pobieram...";
                    string nazwaMiasta = przycisk.Content.ToString() ?? "Nieznane";

                    Stopwatch stoper = Stopwatch.StartNew();
                    string jsonOdpowiedz = await httpClient.GetStringAsync(url);
                    stoper.Stop();

                    using JsonDocument doc = JsonDocument.Parse(jsonOdpowiedz);
                    JsonElement current = doc.RootElement.GetProperty("current");

                    double wilgotnosc = current.GetProperty("relative_humidity_2m").GetDouble();
                    double temperatura = current.GetProperty("temperature_2m").GetDouble();
                    double predkoscWiatru = current.GetProperty("wind_speed_10m").GetDouble();
                    int kodPogody = current.GetProperty("weather_code").GetInt32();
                    double tempOdczuwalna = current.GetProperty("apparent_temperature").GetDouble();    

                    licznikPobran++;
                    string czasPobrania = DateTime.Now.ToString("HH:mm:ss");
                    string czasTrwania = stoper.Elapsed.TotalSeconds.ToString("F2", Polska);
                    string opisPogody = PobierzOpisPogody(kodPogody);

                    TekstWynik.Text = "Aktualna pogoda:";
                    TekstMiasto.Text = $"Miasto: {nazwaMiasta}";
                    TekstTemperatura.Text = $"Temperatura: {temperatura.ToString("F1", Polska)} °C";
                    TekstWiatr.Text = $"Prędkość wiatru: {predkoscWiatru.ToString("F1", Polska)} km/h";
                    TekstWilgotnosc.Text = $"Wilgotność: {wilgotnosc} %";
                    TekstOdczuwalna.Text = $"Temperatura odczuwalna: {tempOdczuwalna.ToString("F1", Polska)} °C";
                    TekstKod.Text = $"Stan pogody: {opisPogody} (kod: {kodPogody})";
                    TekstStatystyki.Text = $"Pobrano o {czasPobrania} | Czas: {czasTrwania} s | Liczba pobrań: {licznikPobran}";
                }
                catch (Exception ex)
                {
                    TekstWynik.Text = $"Błąd pobierania: {ex.Message}";
                    TekstMiasto.Text = "Miasto: -";
                    TekstTemperatura.Text = "Temperatura: -";
                    TekstWiatr.Text = "Prędkość wiatru: -";
                    TekstWilgotnosc.Text = "Wilgotność: -";
                    TekstOdczuwalna.Text = "Temperatura odczuwalna: -";
                    TekstKod.Text = "Stan pogody: -";
                    TekstStatystyki.Text = "";
                }
            }
        }

        private string PobierzOpisPogody(int kod)
        {
            return kod switch
            {
                0 => "Bezchmurnie",
                >= 1 and <= 3 => "Zachmurzenie",
                45 or 48 => "Mgła",
                >= 61 and <= 65 => "Deszcz",
                >= 71 and <= 75 => "Śnieg",
                95 => "Burza",
                _ => "Nieznana pogoda"
            };
        }
    }
}