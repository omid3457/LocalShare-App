
using CommunityToolkit.Mvvm.ComponentModel;
using LocalShare.Enums;
using System;
using System.IO;

namespace LocalShare.Models;

public partial class TransferInfo : ObservableObject
{
    public Guid Id { get; } = Guid.NewGuid();

    [ObservableProperty]
    private string fileName = string.Empty;

    [ObservableProperty]
    private string filePath = string.Empty;

    [ObservableProperty]
    private long fileSize;

    [ObservableProperty]
    private DeviceInfo senderDevice = null!;

    [ObservableProperty]
    private DeviceInfo reciverDevice = null!;

    [ObservableProperty]
    private long bytesTransferred;

    [ObservableProperty]
    private float progressPercentage;

    [ObservableProperty]
    private TransferStatus status;

    [ObservableProperty]
    private TransferMode mode;

    [ObservableProperty]
    private double transferSpeed;

    [ObservableProperty]
    private DateTime startedAt;

    [ObservableProperty]
    private DateTime? completedAt;

    [ObservableProperty]
    private string? errorMessage;

    public TimeSpan ElapsedTime =>
        (CompletedAt ?? DateTime.Now) - StartedAt;

    public TimeSpan? EstimatedRemainingTime
    {
        get
        {
            if (TransferSpeed <= 0 || BytesTransferred <= 0)
                return null;

            long remaining = FileSize - BytesTransferred;

            return TimeSpan.FromSeconds(remaining / TransferSpeed);
        }
    }

    public string TransferDirection =>
        Mode == TransferMode.Sending ? "Outgoing" : "Incoming";

    public string TransferDeviceName =>
        Mode == TransferMode.Sending
            ? ReciverDevice?.DeviceName ?? "Unknown device"
            : SenderDevice?.DeviceName ?? "Unknown device";

    public string TransferredSize =>
        $"{FormatSize(BytesTransferred)} / {FormatSize(FileSize)}";

    public string TransferSpeedDisplay =>
        $"{FormatSize((long)TransferSpeed)}/s";

    public string ElapsedTimeDisplay =>
        ElapsedTime.ToString(@"hh\:mm\:ss");

    public string RemainingTimeDisplay =>
        EstimatedRemainingTime?.ToString(@"hh\:mm\:ss") ?? "--:--:--";

    public void UpdateProgress(TransferProgress progress)
    {
        BytesTransferred = progress.BytesTransferred;
        ProgressPercentage = (float)progress.Percentage;
        TransferSpeed = progress.SpeedBytesPerSecond;

        OnPropertyChanged(nameof(ElapsedTime));
        OnPropertyChanged(nameof(EstimatedRemainingTime));
        OnPropertyChanged(nameof(TransferredSize));
        OnPropertyChanged(nameof(TransferSpeedDisplay));
        OnPropertyChanged(nameof(ElapsedTimeDisplay));
        OnPropertyChanged(nameof(RemainingTimeDisplay));
    }

    private static string FormatSize(long bytes)
    {
        string[] units = ["B", "KB", "MB", "GB", "TB"];

        double size = bytes;
        int unit = 0;

        while (size >= 1024 && unit < units.Length - 1)
        {
            size /= 1024;
            unit++;
        }

        return $"{size:F2} {units[unit]}";
    }
}
