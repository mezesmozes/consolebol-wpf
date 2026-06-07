using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;

namespace SportoloWPF
{
    public partial class MainWindow : Window
    {
        List<Sportolo> sportolok = new List<Sportolo>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnBetoltes_Click(object sender, RoutedEventArgs e)
        {
            sportolok.Clear();
            lbSportolok.Items.Clear();

            string fajlnev = "versenyzok.txt";

            if (!File.Exists(fajlnev))
            {
                MessageBox.Show("Nem található a fájl!");
                return;
            }

            foreach (string sor in File.ReadAllLines(fajlnev))
            {
                Sportolo s = new Sportolo(sor);
                sportolok.Add(s);

                lbSportolok.Items.Add(s);
            }

            double atlag = sportolok.Average(x => x.Pontszam);

            tbAtlag.Text = $"Átlag pontszám: {atlag:F2}";
        }
    }
}