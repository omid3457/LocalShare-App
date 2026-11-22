using System;
using System.Collections.Generic;
using System.Text;

namespace LocalShare.Models
{
    public record TransferProgress(
        long BytesTransferred,
        long TotalBytes,
        double Percentage,
        double SpeedBytesPerSecond
    );
}
