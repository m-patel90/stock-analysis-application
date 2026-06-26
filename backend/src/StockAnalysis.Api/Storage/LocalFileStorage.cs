using System.Text.RegularExpressions;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Configuration;

namespace StockAnalysis.Api.Storage
{
    public class LocalFileStorage
    {
        private readonly string _root;
        private readonly FileExtensionContentTypeProvider _provider = new();

        public LocalFileStorage(IConfiguration config)
        {
            _root = config.GetValue<string>("FileStorage:RootPath") ?? "/data/uploads";
            Directory.CreateDirectory(_root);
        }

        public static string SanitizeFileName(string name)
        {
            name = name.Replace('\\', '_').Replace('/', '_');
            name = Regex.Replace(name, "[^a-zA-Z0-9_.-]", "_");
            return name;
        }

        public async Task<(string filePath, string fileName)> SaveAsync(string symbol, string fileName, Stream content, CancellationToken ct = default)
        {
            symbol = (symbol ?? string.Empty).Trim().ToUpperInvariant();
            fileName = SanitizeFileName(fileName);
            var dir = Path.Combine(_root, symbol);
            Directory.CreateDirectory(dir);
            var path = Path.Combine(dir, fileName);
            using (var fs = System.IO.File.Create(path))
            {
                await content.CopyToAsync(fs, ct);
            }
            return (path, fileName);
        }

        public bool TryGetContentType(string fileName, out string contentType)
        {
            if (!_provider.TryGetContentType(fileName, out contentType!))
            {
                contentType = "application/octet-stream";
            }
            return true;
        }

        public Stream OpenRead(string path)
        {
            return System.IO.File.OpenRead(path);
        }
    }
}
