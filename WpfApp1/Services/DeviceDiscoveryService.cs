
using LocalShare.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LocalShare.Services
{
    public class DeviceDiscoveryService : IAsyncDisposable
    {
        private const int DiscoveryPort = 45872;

        private readonly UdpClient udpClient = new(DiscoveryPort);

        private readonly string deviceId = Guid.NewGuid().ToString("N");
        private readonly string deviceName = Environment.MachineName;

        private readonly Dictionary<string, DeviceInfo> devices = new();
        private readonly Lock devicesLock = new();

        private readonly SemaphoreSlim discoveryLock = new(1, 1);
        private readonly CancellationTokenSource shutdownCts = new();

        private Task? listenerTask;
        private bool isDiscovering;
        private bool isDisposed;

        public DeviceDiscoveryService()
        {
            udpClient.EnableBroadcast = true;
        }

        public Task StartListeningAsync(int httpPort)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            if (httpPort < 1 || httpPort > 65535)
                throw new ArgumentOutOfRangeException(nameof(httpPort));

            if (listenerTask is not null)
                throw new InvalidOperationException(
                    "Discovery listener is already running.");

            listenerTask = ListenAsync(httpPort, shutdownCts.Token);

            return Task.CompletedTask;
        }

        private async Task ListenAsync(
            int httpPort,
            CancellationToken cancellationToken)
        {
            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    var result = await udpClient.ReceiveAsync(cancellationToken);

                    string message = Encoding.UTF8.GetString(result.Buffer);
                    string[] parts = message.Split('|');

                    if (parts.Length == 0)
                        continue;

                    if (parts[0] == "DISCOVER")
                    {
                        if (parts.Length != 2 || parts[1] == deviceId)
                            continue;

                        await SendDiscoveryAsync(
                            result.RemoteEndPoint,
                            httpPort,
                            cancellationToken);
                    }
                    else if (parts[0] == "HERE")
                    {
                        ProcessDiscoveryResponse(parts, result.RemoteEndPoint);
                    }
                }
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                // Normal shutdown.
            }
        }

        public async Task<List<DeviceInfo>> DiscoverDevicesAsync(
            TimeSpan timeout,
            CancellationToken cancellationToken = default)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            if (listenerTask is null)
                throw new InvalidOperationException(
                    "Start the listener first.");

            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(timeout, TimeSpan.Zero);

            await discoveryLock.WaitAsync(cancellationToken);

            try
            {
                lock (devicesLock)
                {
                    devices.Clear();
                    isDiscovering = true;
                }

                byte[] message = Encoding.UTF8.GetBytes(
                    $"DISCOVER|{deviceId}");

                var endpoint = new IPEndPoint(
                    IPAddress.Broadcast,
                    DiscoveryPort);

                await udpClient.SendAsync(
                    message,
                    endpoint,
                    cancellationToken);

                await Task.Delay(timeout, cancellationToken);

                lock (devicesLock)
                {
                    return devices.Values.ToList();
                }
            }
            finally
            {
                lock (devicesLock)
                {
                    isDiscovering = false;
                }

                discoveryLock.Release();
            }
        }

        private async Task SendDiscoveryAsync(
            IPEndPoint destination,
            int httpPort,
            CancellationToken cancellationToken)
        {
            string message =
                $"HERE|{deviceId}|{deviceName}|{httpPort}";

            byte[] data = Encoding.UTF8.GetBytes(message);

            await udpClient.SendAsync(
                data,
                destination,
                cancellationToken);
        }

        private void ProcessDiscoveryResponse(
            string[] parts,
            IPEndPoint remoteEndpoint)
        {
            if (parts.Length != 4)
                return;

            string remoteId = parts[1];

            if (string.IsNullOrWhiteSpace(remoteId) ||
                remoteId == deviceId)
                return;

            if (!int.TryParse(parts[3], out int httpPort) ||
                httpPort < 1 || httpPort > 65535)
                return;

            var device = new DeviceInfo
            {
                DeviceId = remoteId,
                DeviceName = parts[2],
                IpAddress = remoteEndpoint.Address.ToString(),
                Port = httpPort
            };

            lock (devicesLock)
            {
                if (!isDiscovering)
                    return;

                devices[remoteId] = device;
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (isDisposed)
                return;

            isDisposed = true;

            shutdownCts.Cancel();

            if (listenerTask is not null)
                await listenerTask;

            udpClient.Dispose();

            shutdownCts.Dispose();
            discoveryLock.Dispose();
        }
    }
}
