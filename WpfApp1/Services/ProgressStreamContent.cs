using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;

namespace LocalShare.Services
{
    public class ProgressStreamContent : HttpContent
    {
        private readonly Stream source;
        private readonly long size;
        private readonly IProgress<long>? _progress;

        public ProgressStreamContent(Stream stream, IProgress<long>? progress)
        {
            source = stream;
            size = source.Length - source.Position;
            this._progress = progress;
        }

        private new async Task CopyToAsync(Stream destenation, CancellationToken cancellation)
        {
            byte[] buffer = new byte[81920];

            long portion = 0;
            int read;

            while((read = await source.ReadAsync(buffer, cancellation)) > 0)
            {
                await destenation.WriteAsync(buffer.AsMemory(0, read), cancellation);
                portion += read;
                _progress?.Report(portion);
            }

            
        }

        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context, CancellationToken cancellationToken)
        {
            return CopyToAsync(stream, cancellationToken);
        }

        protected override bool TryComputeLength(out long length)
        {
            length = size;
            return true;
        }

        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
        {
            return CopyToAsync(stream, CancellationToken.None);
        }
    }
}
