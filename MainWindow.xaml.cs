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

                    Stopwatch stoper = Stopwatch.StartNew();
                    string jsonOdpowiedz = await httpClient.GetStringAsync(url);
                    stoper.Stop();

                    using JsonDocument doc = JsonDocument.Parse(jsonOdpowiedz);
                    JsonElement current = doc.RootElement.GetProperty("current");
  
                    double wilgotnosc = current.GetProperty("relative_humidity_2m").GetDouble();          
                    double temperatura = current.GetProperty("temperature_2m").GetDouble();
                    double predkoscWiatru = current.GetProperty("wind_speed_10m").GetDouble();
                    double kodPogody = current.GetProperty("weathercode").GetDouble();

                    licznikPobran++;
                    string czasPobrania = DateTime.Now.ToString("HH:mm:ss");
                    string czasTrwania = stoper.Elapsed.TotalSeconds.ToString("F2", Polska);

                    TekstWynik.Text = $"Aktualna pogoda:\n" +
                                      $"- Wilgotność: {wilgotnosc} %\n" +
                                      $"- Temperatura: {temperatura} °C\n" +
                                      $"- Prędkość wiatru: {predkoscWiatru} km/h\n" +
                                      $"- Kod pogody: {kodPogody}\n" +
                                      $"Pobrano o {czasPobrania} | Pobrano w {czasTrwania} s | Liczba pobrań: {licznikPobran}";
                }
                catch (Exception ex)
                {
                    TekstWynik.Text = $"Błąd pobierania: {ex.Message}";
                }
            }
        }
    }
}