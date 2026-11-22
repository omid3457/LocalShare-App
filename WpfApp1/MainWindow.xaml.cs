using LocalShare.Models;
using LocalShare.Services;
using LocalShare.ViewModels;
using Microsoft.Win32;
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

namespace LocalShare
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly DeviceDiscoveryService discoveryService = new();
        private readonly MainViewModel viewModel = new();

        private readonly CancellationTokenSource ctc = new();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = viewModel;
        }


        private async void Button_Click(object sender, RoutedEventArgs e)
        {

            HttpTransferServer server = new();
            HttpTransferClient client = new();

            await server.StartAsync();

            await discoveryService.StartListeningAsync(server.Port);

            var devices = await discoveryService.DiscoverDevicesAsync(
                TimeSpan.FromSeconds(10));

            if (devices.Count == 0)
            {
                MessageBox.Show("No devices found.");
                return;
            }

            foreach (var device in devices)
            {
                viewModel.Devices.Add(device);
            }

            viewModel.SelectedDevice = devices[0];

            MessageBox.Show(devices[0].DeviceName);
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            ctc.Cancel();
        }
    }
}