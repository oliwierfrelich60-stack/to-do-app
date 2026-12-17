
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

namespace praca_na_ocene
{
    ///

    /// Interaction logic for MainWindow.xaml
    ///</summary>
public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void myButton_Click(object sender, RoutedEventArgs e)
        {
            string tytul = texttytul.Text.Trim();
            string data = myDatePicker.Text.Trim();

            if (string.IsNullOrEmpty(tytul) || string.IsNullOrEmpty(data))
            {
                MessageBox.Show("Wpisz tytuł i wybierz datę!");
                return;
            }

            myListview.Items.Add($"{tytul}, {data}");
            texttytul.Clear();

        }
        
    }
}
