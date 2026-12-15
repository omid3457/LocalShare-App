using LocalShare.Models;
using LocalShare.Services;
using LocalShare.ViewModels;
using System.Windows;

namespace LocalShare
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly DeviceDiscoveryService discoveryService = new();
        private readonly MainViewModel viewModel = new();

        private bool isDiscovering;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = viewModel;
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            if (isDiscovering)
                return;

            // Validate the timeout entered by the user.
            if (!int.TryParse(TimeoutTextBox.Text, out int timeout) ||
                timeout < 1 || timeout > 300)
            {
                MessageBox.Show(
                    "Please enter a timeout between 1 and 300 seconds.",
                    "Invalid Timeout",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            try
            {
                isDiscovering = true;

                // Show the discovery state and prevent another search from starting.
                RefreshButton.IsEnabled = false;
                RefreshButton.Content = "Discovering...";
                TimeoutTextBox.IsEnabled = false;
                DiscoveryPanel.Visibility = Visibility.Visible;
                EmptyDevicesPanel.Visibility = Visibility.Collapsed;
                DiscoveryStatusText.Text =
                    $"Listening for devices for up to {timeout} seconds...";

                // Clear only the device list. Do not erase transfer history.
                viewModel.Devices.Clear();
                viewModel.SelectedDevice = null;

                var devices = await discoveryService.DiscoverDevicesAsync(
                    TimeSpan.FromSeconds(timeout));

                foreach (var device in devices)
                {
                    viewModel.Devices.Add(device);
                }

                if (devices.Count > 0)
                {
                    viewModel.SelectedDevice = devices[0];
                }
                else
                {
                    EmptyDevicesPanel.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Device Discovery Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                if (viewModel.Devices.Count == 0)
                    EmptyDevicesPanel.Visibility = Visibility.Visible;
            }
            finally
            {
                // Restore the controls regardless of success or failure.
                isDiscovering = false;
                RefreshButton.IsEnabled = true;
                RefreshButton.Content = "↻   Refresh Devices";
                TimeoutTextBox.IsEnabled = true;
                DiscoveryPanel.Visibility = Visibility.Collapsed;
            }
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            HttpTransferServer server = new();

            await server.StartAsync();

            await discoveryService.StartListeningAsync(server.Port);
        }
    }
}
