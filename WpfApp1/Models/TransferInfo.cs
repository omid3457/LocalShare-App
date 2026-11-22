using LocalShare.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalShare.Models
{
    class TransferInfo
    {
        public Guid Id = Guid.NewGuid();
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public int FileSize { get; set; }
        public required DeviceInfo SenderDevice { get; set; }
        public required DeviceInfo ReciverDevice { get; set; }
        public byte Progress { get; set; }
        public float ProgressPercentage { get; set; }
        public TransferStatus Status { get; set; }
        public TransferMode Mode { get; set; }
        public float TransferSpeed { get; set; }
    }
}
