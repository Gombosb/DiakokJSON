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

namespace DiakokJSON
{
    public class Diak
    {
        //"név": { "keresztnév": "Anna", "vezetéknév": "Nagy" },
        //"telefonszám": "+36301234567",
        //"emailcím": "anna.nagy@example.com",
        //"zsebpénz": 5000,
        //"telefonTípus": "android"

        public Nev nev {  get; set; }
        public String telefonszam { get; set; }
        public string emailcim { get; set; }
        public int zsebpenz {  get; set; }
        public String telefontipus { get; set; }

        public Diak(Nev nev, string telefonszam, string emailcim, int zsebpenz, string telefontipus)
        {
            this.nev = nev;
            this.telefonszam = telefonszam;
            this.emailcim = emailcim;
            this.zsebpenz = zsebpenz;
            this.telefontipus = telefontipus;
        }
    }

    public class Nev
    {
        public string keresztnev { get; set; }
        public string vezeteknev { get; set; }

        public override string ToString()
        {
            return vezeteknev + " " + keresztnev;
        }
        public Nev(string keresztnev, string vezeteknev)
        {
            this.keresztnev = keresztnev;
            this.vezeteknev = vezeteknev;
        }
    }
    public partial class MainWindow : Window
    {
        List<Diak> diakok = new List<Diak>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void feldolgozas(object sender, RoutedEventArgs e, List<Diak>? diakok)
        {
            string jsonfile = File.ReadAllText("diakok.json");
            //MessageBox.Show(jsonfile);
            diakok = JsonSerializer.Deserialize<List<Diak>>(jsonfile);
            dataGrid.ItemsSource = diakok;
        }

        private void HozzaAdas(object sender, RoutedEventArgs e)
        {
            try
            {
                Nev nev = new Nev(keresztNev.Text, vezetekNev.Text);
                Diak ujdiak = new Diak(nev, telefonSzam.Text, emailCim.Text, int.Parse(zsebPenz.Text), telefonTipus.Text);
                diakok.Add(ujdiak);
                dataGrid.Items.Refresh();
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };
                string fajlba = JsonSerializer.Serialize<List<Diak>>(diakok);
                File.WriteAllText("diakok.json", fajlba);
            }
            catch (Exception ex) 
            { 
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}