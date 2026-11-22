using LocalShare.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace LocalShare.ViewModels
{
    class MainViewModel
    {
        public ObservableCollection<DeviceInfo> Devices { get; } = [];
        public ObservableCollection<TransferInfo> Transfers { get; } = [];
        public DeviceInfo? SelectedDevice;
    }
}
