using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace orszagok_doga
{
    public partial class EuropaWindow : Window
    {
        public EuropaWindow(List<Orszagok> orszagok)
        {
            InitializeComponent();

            lstEuropa.ItemsSource = orszagok.Where(o => o.Kontinens.Contains("Európa")).Select(o => $"{o.Nev} – {o.Nepesseg:N0} fő");
        }
    }
}
