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

namespace PenzValto
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private double osszegErtek = 0;
        private double eredmenyErtek = 0;
        public const double EURHUF = 390.27;
        public const double USDHUF = 330.88;
        public const double GBPHUF = 446.70;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void osszeg_TextChanged(object sender, TextChangedEventArgs e)
        {
            double szam;
            if (double.TryParse(osszeg.Text, out szam))
            {
                osszegErtek = szam;
            }
            else
            {
                osszegErtek = 0;
            }
        }

        private void valuta_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            switch (valuta.SelectedIndex)
            {
                case 0:
                    eredmenyErtek = osszegErtek * USDHUF;
                    break;
                case 1:
                    eredmenyErtek = osszegErtek * EURHUF;
                    break;
                case 2:
                    eredmenyErtek = osszegErtek * GBPHUF;
                    break;
                default:
                    eredmenyErtek = 0;
                    break;
            }
        }

        private void atvaltas_Click(object sender, RoutedEventArgs e)
        {
            osszeg_TextChanged(sender, null);
            valuta_SelectionChanged(sender, null);
            if (forintba.IsChecked == true)
            {
                forintba_Checked(sender, null);
            }

            eredmeny.Text = eredmenyErtek.ToString("F2");
        }

        private void torles_Click(object sender, RoutedEventArgs e)
        {
            osszeg.Text = "";
        }

        private void forintba_Checked(object sender, RoutedEventArgs e)
        {
            switch (valuta.SelectedIndex)
            {
                case 0:
                    eredmenyErtek = osszegErtek / USDHUF;
                    break;
                case 1:
                    eredmenyErtek = osszegErtek / EURHUF;
                    break;
                case 2:
                    eredmenyErtek = osszegErtek / GBPHUF;
                    break;
                default:
                    eredmenyErtek = 0;
                    break;
            }
        }
    }
}