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

namespace wpf_ćwiczenia_2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void oblicz_pole_kwadratu(object sender, RoutedEventArgs e)
        {
            int bok_kw;
            if (int.TryParse(bok_kwadratu.Text, out bok_kw))
            {
                var pole = bok_kw * bok_kw;
                pole_kwadratu.Text = pole.ToString();
            }
            else
            {
                MessageBox.Show("dane muszą być liczbą");
            }
        }

        private void oblicz_obwód_kwadratu(object sender, RoutedEventArgs e)
        {
            int bok_kw;
            if (int.TryParse(bok_kwadratu.Text, out bok_kw))
            {
                var pole = bok_kw * 4;
                pole_kwadratu.Text = pole.ToString();
            }
            else
            {
                MessageBox.Show("dane muszą być liczbą");
            }
        }

        private void pole_prostokąt(object sender, RoutedEventArgs e)
        {
            int bok_1, bok_2;
            if(int.TryParse(bok_prostokąta_1.Text, out bok_1) && int.TryParse(bok_prostokąta_2.Text, out bok_2)) {
                var pole_pr = bok_1 * bok_2;
                pole_prostokąta.Text = pole_pr.ToString();
            }
            else
            {
                MessageBox.Show("dane muszą być liczbą");
            }
        }

        private void obwód_prostokąta(object sender, RoutedEventArgs e)
        {
            int bok_1, bok_2;
            if (int.TryParse(bok_prostokąta_1.Text, out bok_1) && int.TryParse(bok_prostokąta_2.Text, out bok_2))
            {
                var obwod = bok_1 * 2 + bok_2 * 2;
                obówd_prostokąta.Text = obwod.ToString();
            }
            else
            {
                MessageBox.Show("dane muszą być liczbą");
            }
        }
    }
}
