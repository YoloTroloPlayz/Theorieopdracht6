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
using System.IO.Ports;
using System.IO;

namespace Theorieopdracht6
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        SerialPort geselecteerdePoort;

        public MainWindow()
        {
            InitializeComponent();
            CmbPort.ItemsSource = System.IO.Ports.SerialPort.GetPortNames();
        }

        private void CmbPort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            geselecteerdePoort = new SerialPort(CmbPort.SelectedItem.ToString(), 115200);
            geselecteerdePoort.DataReceived += DataReceived;
            geselecteerdePoort.Open();
        }

        private void DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string lijn = geselecteerdePoort.ReadLine();

            Dispatcher.Invoke(() =>
            {
                LblPower.Content = lijn;
            });
        }

        private void btnDisconnect_Click(object sender, RoutedEventArgs e)
        {
            geselecteerdePoort.Close();
        }
    }
}