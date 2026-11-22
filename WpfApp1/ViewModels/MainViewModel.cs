
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LocalShare.Enums;
using LocalShare.Models;
using LocalShare.Services;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.IO;
using System.Net;

namespace LocalShare.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly HttpTransferClient transferClient = new();

        private readonly Dictionary<Guid, CancellationTokenSource>
            cancellationSources = [];

        public ObservableCollection<DeviceInfo> Devices { get; } = [];
        public ObservableCollection<TransferInfo> Transfers { get; } = [];

        [ObservableProperty]
        private DateTime startedAt;

        [ObservableProperty]
        private DateTime? completedAt;

        [ObservableProperty]
        private string? errorMessage;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(SendFileCommand))]
        private DeviceInfo? selectedDevice;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(SendFileCommand))]
        private string selectedFilePath = string.Empty;

        private bool CanSendFile()
        {
            return SelectedDevice != null
                && !string.IsNullOrWhiteSpace(SelectedFilePath)
                && File.Exists(SelectedFilePath);
        }

        [RelayCommand]
        private void BrowseFile()
        {
            var dialog = new OpenFileDialog
            {
                Title = "Select a file to send",
                CheckFileExists = true,
                Multiselect = false
            };

            if (dialog.ShowDialog() == true)
            {
                SelectedFilePath = dialog.FileName;
            }
        }

        [RelayCommand(CanExecute = nameof(CanSendFile))]
        private async Task SendFileAsync()
        {
            if (SelectedDevice == null ||
                !IPAddress.TryParse(SelectedDevice.IpAddress, out var destinationIp))
            {
                return;
            }

            var fileInfo = new FileInfo(SelectedFilePath);

            var transfer = new TransferInfo
            {
                FileName = fileInfo.Name,
                FilePath = fileInfo.FullName,
                FileSize = fileInfo.Length,

                SenderDevice = new DeviceInfo
                {
                    DeviceId = "local",
                    DeviceName = Environment.MachineName
                },

                ReciverDevice = SelectedDevice,

                Mode = TransferMode.Sending,
                Status = TransferStatus.Pendding,
                StartedAt = DateTime.Now
            };

            // Add the card before starting the actual transfer.
            Transfers.Insert(0, transfer);

            var cancellationSource = new CancellationTokenSource();
            cancellationSources[transfer.Id] = cancellationSource;

            try
            {
                // Progress<T> captures the current UI synchronization context.
                // Each reporter updates only its own transfer.
                IProgress<TransferProgress> progress =
                    new Progress<TransferProgress>(transfer.UpdateProgress);

                await transferClient.SendFileAsync(
                    transfer.FilePath,
                    destinationIp,
                    SelectedDevice.Port,
                    cancellationSource.Token,
                    progress);

                transfer.BytesTransferred = transfer.FileSize;
                transfer.ProgressPercentage = 100;
                transfer.TransferSpeed = 0;

                transfer.Status = TransferStatus.Complete;
                transfer.CompletedAt = DateTime.Now;
            }
            catch (OperationCanceledException)
            {
                transfer.Status = TransferStatus.Canceled;
                transfer.CompletedAt = DateTime.Now;
            }
            catch (Exception ex)
            {
                transfer.Status = TransferStatus.Faild;
                transfer.ErrorMessage = ex.Message;
                transfer.CompletedAt = DateTime.Now;
            }
            finally
            {
                cancellationSources.Remove(transfer.Id);
                cancellationSource.Dispose();
            }
        }

        [RelayCommand]
        private void CancelTransfer(TransferInfo? transfer)
        {
            if (transfer == null)
                return;

            if (cancellationSources.TryGetValue(
                transfer.Id, out var cancellationSource))
            {
                cancellationSource.Cancel();
            }
        }
    }
}
