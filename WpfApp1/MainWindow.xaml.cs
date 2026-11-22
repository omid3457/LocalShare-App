using System.Net;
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
using LocalShare.Services;
using Microsoft.Win32;

namespace LocalShare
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

        private async void Button_Click(object sender, RoutedEventArgs e)
        {

            HttpTransferServer server = new();
            DeviceDiscoveryService discoveryService = new();
            HttpTransferClient client = new();

            await server.StartAsync();
            await discoveryService.StartListeningAsync(server.Port);

            var devices = await discoveryService.DiscoverDevicesAsync(TimeSpan.FromSeconds(20));

            var ip = devices[0].IpAddress;

            MessageBox.Show(devices[0].DeviceName);

            OpenFileDialog dialog = new();

            dialog.ShowDialog();

            await client.SendFileAsync(dialog.FileName, IPAddress.Parse(ip), devices[0].Port, CancellationToken.None);
        }
    }
}