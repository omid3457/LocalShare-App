
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace LocalShare.Services
{
    public class ProgressStreamContent : HttpContent
    {
        private readonly Stream source;
        private readonly long size;
        private readonly IProgress<long>? progress;

        public ProgressStreamContent(
            Stream stream,
            IProgress<long>? progress = null)
        {
            source = stream;
            size = source.Length - source.Position;
            this.progress = progress;
        }

        private async Task CopySourceToAsync(
            Stream destination,
            CancellationToken cancellationToken)
        {
            byte[] buffer = new byte[81920];

            long bytesCopied = 0;
            int read;

            while ((read = await source.ReadAsync(
                buffer.AsMemory(0, buffer.Length),
                cancellationToken)) > 0)
            {
                await destination.WriteAsync(
                    buffer.AsMemory(0, read),
                    cancellationToken);

                bytesCopied += read;

                progress?.Report(bytesCopied);
            }
        }

        protected override Task SerializeToStreamAsync(
            Stream stream,
            TransportContext? context)
        {
            return CopySourceToAsync(
                stream,
                CancellationToken.None);
        }

        protected override Task SerializeToStreamAsync(
            Stream stream,
            TransportContext? context,
            CancellationToken cancellationToken)
        {
            return CopySourceToAsync(
                stream,
                cancellationToken);
        }

        protected override bool TryComputeLength(out long length)
        {
            length = size;
            return true;
        }
    }
}
