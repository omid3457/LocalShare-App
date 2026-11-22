
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace LocalShare.Services
{
    public class HttpTransferClient
    {
        private readonly HttpClient client = new();

        public async Task SendFileAsync(string filePath, IPAddress destinationIp, int destinationPort, CancellationToken cancellationToken)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("File does not exist.", filePath);


            string filename = Path.GetFileName(filePath);

            await using var file = File.OpenRead(filePath);

            var progress = new Progress<long>(bytesSent =>
            {
                double percentage = (double)bytesSent / file.Length * 100;

            });
            using var content = new ProgressStreamContent(file, progress);

            content.Headers.ContentType =
                new MediaTypeHeaderValue("application/octet-stream");

            var url = new Uri(
                $"http://{destinationIp}:{destinationPort}/upload");

            using var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = content
            };

            request.Headers.Add("X-File-Name", filename);

            using var response = await client.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);

            response.EnsureSuccessStatusCode();
        }
    }
}
