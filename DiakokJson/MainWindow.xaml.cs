using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DiakokJson
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private void kiiras()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajlba = JsonSerializer.Serialize<List<Diak>>(diakok, options);
            File.WriteAllText("diakok.json", fajlba);
        }
        List<Diak> diakok = new List<Diak>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void feldolgozas(object sender, RoutedEventArgs e)
        {
            string jsonfile = File.ReadAllText("diakok.json");
            diakok = JsonSerializer.Deserialize<List<Diak>>(jsonfile);
            dg.ItemsSource = diakok;
        }

        private void hozzaadas(object sender, RoutedEventArgs e)
        {
            try
            {
                Nev nev = new Nev(kernev.Text, veznev.Text);
                Diak ujdiak = new Diak(nev, telszam.Text, email.Text, int.Parse(zsebpenz.Text), telefontipus.Text);
                diakok.Add(ujdiak);
                dg.Items.Refresh();
                kiiras();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void torles(object sender, RoutedEventArgs e)
        {
            if (dg.SelectedItem is Diak)
            {
                diakok.Remove((Diak)dg.SelectedItem);
                dg.Items.Refresh();
                kiiras();
            }
        }

        private void modositas(object sender, RoutedEventArgs e)
        {
            if (dg.SelectedItem is not Diak d)
            {
                MessageBox.Show("Előbb jelölj ki egy diákot!");
                return;
            }

            

            d.név = new Nev(kernev.Text, veznev.Text);
            d.telefonszám = telszam.Text;
            d.emailcím = email.Text;
            d.zsebpénz = int.Parse(zsebpenz.Text);
            d.telefonTípus = telefontipus.Text;

            dg.Items.Refresh();
            kiiras();
        }

        private void betoltes(object sender, SelectionChangedEventArgs e)
        {
            Diak d = (Diak)dg.SelectedItem;
            veznev.Text = d.név.vezetéknév;
            kernev.Text = d.név.keresztnév;
            telszam.Text = d.telefonszám;
            email.Text = d.emailcím;
            zsebpenz.Text = d.zsebpénz.ToString();
            telefontipus.SelectedValue = d.telefonTípus;
        }
    }
}