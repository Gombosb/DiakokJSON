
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

        public Nev nev { get; set; }
        public String telefonszam { get; set; }
        public string emailcim { get; set; }
        public int zsebpenz { get; set; }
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
            dataGrid.ItemsSource = diakok;
        }

        private void feldolgozas(object sender, RoutedEventArgs e)
        {
            string jsonfile = File.ReadAllText("diakok.json");
            diakok = JsonSerializer.Deserialize<List<Diak>>(jsonfile) ?? new List<Diak>();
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
                Jsonkiiaras();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Jsonkiiaras()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajlba = JsonSerializer.Serialize<List<Diak>>(diakok, options);
            File.WriteAllText("diakok.json", fajlba);
        }

        private void Torles(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Diak)
            {
                diakok.Remove((Diak)dataGrid.SelectedItem);
                dataGrid.Items.Refresh();
                Jsonkiiaras();
            }
        }

        private void Betoltes(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Diak)
            {
                Diak d = (Diak)dataGrid.SelectedItem;
                vezetekNev.Text = d.nev.vezeteknev;
                keresztNev.Text = d.nev.keresztnev;
                telefonSzam.Text = d.telefonszam;
                emailCim.Text = d.emailcim;
                zsebPenz.Text = "" + d.zsebpenz;
                telefonTipus.Text = d.telefontipus;
            }
        }

        private void Modositas(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Diak)
            {
                Torles(sender, e);
                HozzaAdas(sender, e);
                vezetekNev.Text = "";
                keresztNev.Text = "";
                telefonSzam.Text = "";
                emailCim.Text = "";
                zsebPenz.Text = "";
                telefonTipus.SelectedIndex = -1;
            }
        }
    }
}
