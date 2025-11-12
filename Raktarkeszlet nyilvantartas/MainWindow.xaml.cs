using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Raktarkeszlet_nyilvantartas
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window

    {
        private const string filePath = "raktarkeszlet.txt";
        int osszdarab = 0;
        int darab = 0;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnHozzaad_Click(object sender, RoutedEventArgs e)
        {
            string termekNev = txtTermek.Text.Trim();
            string termekMennyiseg = txtMennyiseg.Text.Trim();
            string termekAr = txtAr.Text.Trim();

            if (string.IsNullOrEmpty(termekNev) || string.IsNullOrEmpty(termekMennyiseg) || string.IsNullOrEmpty(termekAr))
            {
                MessageBox.Show("Kérem, töltse ki az összes mezőt!", "Hiányzó adat", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            else if (!int.TryParse(termekMennyiseg, out int mennyiseg) || mennyiseg < 0)
            {
                MessageBox.Show("Kérem, adjon meg egy érvényes mennyiséget!", "Érvénytelen adat", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            else if (!int.TryParse(termekAr, out int ar) || ar < 0)
            {
                MessageBox.Show("Kérem, adjon meg egy érvényes árat!", "Érvénytelen adat", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;


            }

            darab = int.Parse(termekMennyiseg);
            osszdarab += darab;
            lblOsszDarab.Content = $"{osszdarab} db";
            string ujTermek = $"Termék neve: {termekNev}; mennyiség: {termekMennyiseg} db; Egységár: {termekAr} Ft";

            lstTermekek.Items.Add(ujTermek);

        }

        private void Betoltes()
        {
            lstTermekek.Items.Clear();
            if (!File.Exists(filePath))
                return;
            var lines = File.ReadAllLines(filePath, Encoding.UTF8);
            foreach (var line in lines)
            {
                var parts = line.Split(";");
                if (parts.Length == 3)
                {
                    var item = new ListBoxItem
                    {
                        Content = $"Termék neve: {parts[0]}; mennyiség: {parts[1]} db; Egységár: {parts[2]} Ft"
                    };
                    lstTermekek.Items.Add(item);
                }

            }
        }

        private void btnBetoltes_Click(object sender, RoutedEventArgs e)
        {
            Betoltes();
            MessageBox.Show("Adatok betöltve a fájlból.", "Betöltés sikeres", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnTorol_Click(object sender, RoutedEventArgs e)
        {
            if (lstTermekek.SelectedItem != null)
            {
                string item = lstTermekek.SelectedItem.ToString();
                var parts = item.Split(';');
                string mennyisegStr = parts[1].Split(':')[1].Trim().Split(' ')[0];
                if (int.TryParse(mennyisegStr, out int mennyiseg))
                {
                    osszdarab -= mennyiseg;
                }

                lblOsszDarab.Content = $"{osszdarab} db";
                lstTermekek.Items.Remove(lstTermekek.SelectedItem);
            }
        }


        private void btnMent_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(filePath, false, Encoding.UTF8))
                {
                    foreach (var item in lstTermekek.Items)
                    {
                        string itemStr = item.ToString();
                        string[] parts = itemStr.Split(';');
                       
                        if (parts.Length == 3)
                        {
                            string termekNev = parts[0].Split(':')[1].Trim();
                            string termekMennyiseg = parts[1].Split(':')[1].Trim().Split(' ')[0];
                            string termekAr = parts[2].Split(':')[1].Trim().Split(' ')[0];
                            sw.WriteLine($"{termekNev};{termekMennyiseg};{termekAr}");
                        }

                    }
                }
                MessageBox.Show("Adatok mentve a fájlba.", "Mentés sikeres", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Hiba történt a fájl mentése során: {ex.Message}", "Mentési hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
