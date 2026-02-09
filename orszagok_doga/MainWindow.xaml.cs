using Microsoft.Win32;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;

namespace orszagok_doga
{
    public partial class MainWindow : Window
    {
        List<Orszagok> orszagok = new List<Orszagok>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
        private void btnMegszamol_Click(object sender, RoutedEventArgs e)
        {
            int db = 0;

            if (rbNagy.IsChecked == true)
                db = orszagok.Count(o => o.Nepesseg > 10_000_000);

            if (rbKicsi.IsChecked == true)
                db = orszagok.Count(o => o.Nepesseg <= 10_000_000);

            txtDb.Text = db.ToString();
        }

        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            try
            {
                if (ofd.ShowDialog() == true)
                {
                    orszagok.Clear();

                    StreamReader sr = new StreamReader(ofd.FileName, Encoding.UTF8);

                    while (!sr.EndOfStream)
                    {
                        string nev = sr.ReadLine();
                        string nepessegSor = sr.ReadLine();
                        string kontinens = sr.ReadLine();

                        if (nev == null || nepessegSor == null || kontinens == null)
                            break;

                        orszagok.Add(new Orszagok(
                            nev,
                            int.Parse(nepessegSor) * 1000,
                            kontinens
                        ));
                    }

                    sr.Close();

                    dtgAdatok.ItemsSource = null;
                    dtgAdatok.ItemsSource = orszagok;

                   
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Információ",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        private void btnAvrage_Click(object sender, RoutedEventArgs e)
        {
            double atlag = orszagok.Average(o => o.Nepesseg);

            MessageBox.Show(
                $"Átlag népesség: {atlag:N0} fő",
                "Átlag");
        }

        private void miEuropa_Click(object sender, RoutedEventArgs e)
        {
            EuropaWindow win = new EuropaWindow(orszagok);
            win.ShowDialog();
        }

        private void btnWrite_Click(object sender, RoutedEventArgs e)
        {
            if (cmbValasztas.SelectedIndex == -1)
            {
                MessageBox.Show("Válassz a listából!");
                return;
            }

            Orszagok o;

            if (cmbValasztas.SelectedIndex == 0)
            {
                o = orszagok.OrderByDescending(x => x.Nepesseg).First();
            }
            else
            {
                o = orszagok.OrderBy(x => x.Nepesseg).First();
            }

            lblEredmeny.Content =
                $"{o.Nev} – {o.Nepesseg:N0} fő";
        }
    }
}

