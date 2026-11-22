using System;
using System.Collections.Generic;
using System.Text;

namespace LocalShare.Models
{
    public class DeviceInfo
    {
        public string DeviceId { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public int Port { get; set; } = 8000;
        public bool IsOnline { get; set; }
        public DateTime LastSeen { get; set; }
    }
}
