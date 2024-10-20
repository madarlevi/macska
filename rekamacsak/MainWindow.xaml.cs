using System;
using System.IO;
using System.Media;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using Path = System.IO.Path;

namespace rekamacsak
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MediaPlayer player = new MediaPlayer();
        public string version = "3.1.0";
        public int dagatsag = 0;
        public int szomj = 0;
        public int ehseg = 0;
        public int faratsag = 0;
        public int score = 0;
        public string scoreok = "";
        public int kr = 0;

        public MainWindow()
        {
            InitializeComponent();
            Ehseg();
            Hteszt();
            Mero();
            vil.Text = $"A Rekordod: {Betöltés()}";
            CheckVersionAsync();
        }
        private async void CheckVersionAsync()
        {
            string latestVersion = (await GetVersionFromUrlAsync()).Trim();
            if (version != latestVersion)
            {
                MessageBox.Show($"Új verzio érhető el: {latestVersion}\nLetölés: https://github.com/levi-python/macska");
            }
        }
        private async void Mero()
        {
            while (true)
            {
                dagatsagmero.Text = $"Dagatság: {dagatsag}";
                ehsegmero.Text = $"Éhség: {ehseg}";
                szomjmero.Text = $"Szomjuság: {szomj}";
                Faratsagmero.Text = $"Fáratság: {faratsag}";
                scoremero.Text = $"Score: {score}";
                scok.Text = $"{scoreok}";
                await Task.Delay(10);
            }
        }
        private async void Hteszt()
        {
            while (true)
            {   
                if (ehseg > 9)
                {
                    if (Betöltés() < score)
                    {
                        Mentés(score);
                        vil.Text = $"A Rekodod: {Betöltés()}";
                        kr = Betöltés();
                        Halal($"A macska meghatl,\nTe megdöntötted a rekordt\nEddigi rekord: {kr}, Új rekod: {score}");
                    }
                    else
                    {
                        Halal($"A macska éhenhalt\nScore: {score}");
                    }
                }
                else if (dagatsag > 9)
                {
                    if (Betöltés() < score)
                    {
                        Mentés(score);
                        vil.Text = $"A Rekodod: {Betöltés()}";
                        kr = Betöltés();
                        Halal($"A macska meghatl,\nTe megdöntötted a rekordt\nEddigi rekord: {kr}, Új rekod: {score}");
                    }
                    else
                    {
                        Halal($"A macska nagyon elhizott, és meghalt\nScore: {score}");
                    }
                }
                else if (szomj > 9)
                {
                    if (Betöltés() < score)
                    {
                        Mentés(score);
                        vil.Text = $"A Rekodod: {Betöltés()}";
                        kr = Betöltés();
                        Halal($"A macska meghatl,\nTe megdöntötted a rekordt\nEddigi rekord: {kr}, Új rekod: {score}");
                    }
                    else
                    {
                        Halal($"A macska szomjanhalt\nScore: {score}");
                    }
                }
                await Task.Delay(10);
            }
        }
        private async void Ehseg()
        {
            while (true)
            {
                ehseg++;
                if (faratsag > 0)
                {
                    faratsag--;
                }
                score += 10;
                scoreok = "Idő +10";
                await Task.Delay(5000);
            }
        }
        private void Halal(string ok)
        {
            kereszt.Visibility = Visibility.Visible;
            macska.Visibility = Visibility.Collapsed;
            MessageBox.Show($"{ok}");
            szomj = 0;
            ehseg = 0;
            dagatsag = 0;
            faratsag = 0;
            score = 0;
            kereszt.Visibility = Visibility.Collapsed;
            macska.Visibility = Visibility.Visible;
        }
        private async Task<string> GetVersionFromUrlAsync()
        {
            string url = "https://raw.githubusercontent.com/levi-python/macska/refs/heads/main/version.txt";
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string content = await client.GetStringAsync(url);
                    return content;
                }
                catch (HttpRequestException e)
                {
                    MessageBox.Show(e.Message);
                    return "";
                }
            }
        }
        private string GetAppDataPath()
        {
            string folder = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string appFolder = Path.Combine(folder, "RekamacsakApp");
            if (!Directory.Exists(appFolder))
            {
                Directory.CreateDirectory(appFolder);
            }

            string filePath = Path.Combine(appFolder, "rekordok.json");

            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, "0");
            }

            return filePath;
        }
        public void Mentés(int szam)
        {
            try
            {
                string path = GetAppDataPath();
                File.WriteAllText(path, szam.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba történt a fájl mentésekor: {ex.Message}");
            }
        }
        public int Betöltés()
        {
            try
            {
                string path = GetAppDataPath();
                if (File.Exists(path))
                {
                    string tartalom = File.ReadAllText(path);
                    return int.Parse(tartalom);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba történt a fájl betöltésekor: {ex.Message}");
            }
            return 0;

        }
        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            keksz.Visibility = Visibility.Visible;
            try
            {
                player.Open(new Uri("eves.mp3", UriKind.Relative));
                player.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba a hang lejátszása közben: " + ex.Message);
            }
            for (int i = 0; i < 100; i++)
            {
                keksz.Margin = new Thickness(keksz.Margin.Left + 1, keksz.Margin.Top, 0, 0);
                await Task.Delay(1);
            }
            keksz.Margin = new Thickness(1500, keksz.Margin.Top, 0, 0);
            keksz.Visibility = Visibility.Collapsed;
            dagatsag++;
            szomj++;
            if (ehseg > 2)
            {
                ehseg -= 3;
            }
            else
            { 
                ehseg = 0;
            }
            score += 10;
            scoreok = "Keksz +10";
        }
        private async void Button_Click_1(object sender, RoutedEventArgs e)
        {
            viz.Visibility = Visibility.Visible;
            try
            {
                player.Open(new Uri("ivas2.mp3", UriKind.Relative));
                player.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba a hang lejátszása közben: " + ex.Message);
            }
            for (int i = 0; i < 50; i++)
            {
                viz.Margin = new Thickness(viz.Margin.Left + 1, viz.Margin.Top, 0, 0);
                await Task.Delay(5);
            }
            viz.Margin = new Thickness(1500, viz.Margin.Top, 0, 0);
            viz.Visibility = Visibility.Collapsed;
            if (szomj > 2)
            {
                szomj -= 3;
            }
            else
            {
                szomj = 0;
            }
            ehseg++;
            score += 30;
            scoreok = "Víz +30";
        }

        private async void edz_Click(object sender, RoutedEventArgs e)
        {
            if (faratsag < 10)
            {
                futogep.Visibility = Visibility.Visible;
                try
                {
                    player.Open(new Uri("futas.mp3", UriKind.Relative));
                    player.Play();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hiba a hang lejátszása közben: " + ex.Message);
                }
                for (int i = 5; i > 0; i -= 1)
                {
                    viszaszam.Text = $"{i}";
                    await Task.Delay(1000);
                }
                viszaszam.Text = "";
                if (dagatsag > 2)
                {
                    dagatsag -= 3;
                }
                else
                {
                    dagatsag = 0;
                }
                szomj += 3;
                ehseg += 2;
                score += 50;
                scoreok = "Edzés +50";
                faratsag += 2;
                futogep.Visibility = Visibility.Collapsed;
                player.Close();
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}