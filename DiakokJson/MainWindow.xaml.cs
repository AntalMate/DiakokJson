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
        List<Diak> diakok = new List<Diak>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void feldolgozas(object sender, RoutedEventArgs e)
        {
            string jsonfile = File.ReadAllText("diakok.json");
            MessageBox.Show(jsonfile);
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
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder=JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };
                string fajlba = JsonSerializer.Serialize<List<Diak>>(diakok, options);
                File.WriteAllText("diakok.json", fajlba);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}