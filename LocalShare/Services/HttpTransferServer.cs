using System;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using Microsoft.Win32;

namespace LocalShare.Services
{
    public class HttpTransferServer : IAsyncDisposable
    {
        private WebApplication? app;
        private int? port;

        public int Port =>
            port ?? throw new InvalidOperationException("Server is not running.");

        public async Task StartAsync()
        {
            if (app is not null)
                throw new InvalidOperationException("Server is already running.");

            var ip = NetworkService.GetDeviceIP();

            if (ip is null)
                throw new InvalidOperationException("No suitable network interface found.");

            var builder = WebApplication.CreateBuilder(new WebApplicationOptions
            {
                ContentRootPath = AppContext.BaseDirectory,
                Args = []
            });

            builder.WebHost.UseUrls($"http://{ip}:0");

            var newApp = builder.Build();

            try
            {
                _ = newApp.MapPost("/upload", (Delegate)RequestHandler);
                await newApp.StartAsync();

                var server = newApp.Services.GetRequiredService<IServer>();
                var addresses = server.Features.Get<IServerAddressesFeature>();

                var address = addresses?.Addresses.FirstOrDefault();

                if (address is null)
                    throw new InvalidOperationException("Could not determine the server address.");

                port = new Uri(address).Port;
                app = newApp;
            }
            catch
            {
                await newApp.DisposeAsync();
                throw;
            }
        }

        public async Task StopAsync()
        {
            if (app is null)
                return;

            var currentApp = app;

            app = null;
            port = null;

            await currentApp.StopAsync();
            await currentApp.DisposeAsync();
        }

        public async ValueTask DisposeAsync()
        {
            await StopAsync();
        }

        private static async Task<IResult> RequestHandler(HttpContext context)
        {
            var request = context.Request;

            // 1. Validate filename
            if (!request.Headers.TryGetValue("X-File-Name", out var header))
                return Results.BadRequest("Missing filename.");

            string? fileName = header.ToString();

            if (string.IsNullOrWhiteSpace(fileName))
                return Results.BadRequest("Invalid filename.");

            fileName = Path.GetFileName(fileName);

            if (string.IsNullOrWhiteSpace(fileName) ||
                fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                return Results.BadRequest("Invalid filename.");
            }

            // 2. Prepare destination directory
            string directory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "LocalShare",
                "ReceivedFiles");

            Directory.CreateDirectory(directory);

            string destination = Path.Combine(directory, fileName);

            // 3. Create file without overwriting existing files
            FileStream file;

            try
            {
                file = new FileStream(
                    destination,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None,
                    bufferSize: 81920,
                    useAsync: true);
            }
            catch (IOException)
            {
                return Results.Conflict("A file with that name already exists.");
            }
            catch (UnauthorizedAccessException)
            {
                return Results.Problem("Access denied while creating the destination file.");
            }

            // 4. Receive file
            try
            {
                await using (file)
                {
                    await request.Body.CopyToAsync(
                        file,
                        context.RequestAborted);
                }

                return Results.Ok(new { Message = "File received successfully." });
            }
            catch (OperationCanceledException)
            {
                TryDelete(destination);
                return Results.Empty;
            }
            catch (IOException)
            {
                TryDelete(destination);
                return Results.Problem("An error occurred while receiving the file.");
            }
            catch
            {
                TryDelete(destination);
                throw;
            }
        }

        private static void TryDelete(string path)
        {
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch (IOException)
            {
                // Cleanup failed. The incomplete file may need manual removal.
            }
            catch (UnauthorizedAccessException)
            {
                // Cleanup failed due to insufficient permissions.
            }
        }
    }
}
