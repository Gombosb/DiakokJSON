using System.IO;
using System.Text;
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
        public String telefonTipus { get; set; }

        public Diak(Nev nev, string telefonszam, string emailcim, int zsebpenz, string telefonTipus)
        {
            this.nev = nev;
            this.telefonszam = telefonszam;
            this.emailcim = emailcim;
            this.zsebpenz = zsebpenz;
            this.telefonTipus = telefonTipus;
        }
    }

    public class Nev
    {
        public string keresztnev { get; set; }
        public string vezeteknev { get; set; }

        public Nev(string keresztnev, string vezeteknev)
        {
            this.keresztnev = keresztnev;
            this.vezeteknev = vezeteknev;
        }
    }
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void feldolgozas(object sender, RoutedEventArgs e)
        {
            string jsonfile = File.ReadAllText("C:\\Users\\Gombosb\\source\\repos\\DiakokJSON\\DiakokJSON\\diakok.json");
            //MessageBox.Show(jsonfile);
            List<Diak> diakok = JsonSerializer.Deserialize<List<Diak>>(jsonfile);
        }
    }
}