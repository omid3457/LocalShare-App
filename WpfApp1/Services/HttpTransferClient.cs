
using LocalShare.Models;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;

namespace LocalShare.Services
{
    public class HttpTransferClient
    {
        private readonly HttpClient client = new();

        public async Task SendFileAsync(
            string filePath,
            IPAddress destinationIp,
            int destinationPort,
            CancellationToken cancellationToken,
            IProgress<TransferProgress>? progress = null)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException(
                    "File does not exist.", filePath);

            string filename = Path.GetFileName(filePath);

            await using var file = File.OpenRead(filePath);

            long totalBytes = file.Length;

            long previousBytes = 0;
            TimeSpan previousElapsed = TimeSpan.Zero;

            var stopwatch = new Stopwatch();

            // Runs synchronously on the reporting thread.
            var streamProgress = new InlineProgress<long>(bytesSent =>
            {
                TimeSpan elapsed = stopwatch.Elapsed;

                long deltaBytes = bytesSent - previousBytes;
                double deltaSeconds =
                    (elapsed - previousElapsed).TotalSeconds;

                double speed = deltaSeconds > 0
                    ? deltaBytes / deltaSeconds
                    : 0;

                double percentage = totalBytes > 0
                    ? (double)bytesSent / totalBytes * 100
                    : 100;

                progress?.Report(new TransferProgress(
                    bytesSent,
                    totalBytes,
                    percentage,
                    speed
                ));

                previousBytes = bytesSent;
                previousElapsed = elapsed;
            });

            using var content = new ProgressStreamContent(
                file, streamProgress);

            content.Headers.ContentType =
                new MediaTypeHeaderValue("application/octet-stream");

            var url = new Uri(
                $"http://{destinationIp}:{destinationPort}/upload");

            using var request = new HttpRequestMessage(
                HttpMethod.Post, url)
            {
                Content = content
            };

            request.Headers.Add("X-File-Name", filename);

            stopwatch.Start();

            using var response = await client.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);

            response.EnsureSuccessStatusCode();
        }

        private sealed class InlineProgress<T>(Action<T> action)
            : IProgress<T>
        {
            public void Report(T value) => action(value);
        }
    }
}
