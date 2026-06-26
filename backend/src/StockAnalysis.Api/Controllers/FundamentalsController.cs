using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockAnalysis.Api.Data;
using StockAnalysis.Api.Models;
using StockAnalysis.Api.Storage;

namespace StockAnalysis.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FundamentalsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly LocalFileStorage _storage;
        public FundamentalsController(ApplicationDbContext db, LocalFileStorage storage)
        {
            _db = db;
            _storage = storage;
        }

        [HttpPost("upload")]
        [RequestSizeLimit(1024L * 1024L * 100L)]
        public async Task<IActionResult> Upload([FromForm] string symbol, [FromForm] string? fileType, [FromForm] IFormFile file)
        {
            symbol = (symbol ?? string.Empty).Trim().ToUpperInvariant();
            if (file == null || file.Length == 0) return BadRequest("File required");
            using var stream = file.OpenReadStream();
            var (path, storedName) = await _storage.SaveAsync(symbol, file.FileName, stream);
            var rec = new FundamentalFile
            {
                Symbol = symbol,
                FileName = storedName,
                FilePath = path,
                FileType = fileType,
                UploadedAt = DateTime.UtcNow
            };
            _db.FundamentalFiles.Add(rec);
            await _db.SaveChangesAsync();
            return Ok(new { rec.Id, rec.Symbol, rec.FileName, rec.FileType, rec.UploadedAt });
        }

        [HttpGet("{id:int}/download")]
        public async Task<IActionResult> Download(int id)
        {
            var rec = await _db.FundamentalFiles.FirstOrDefaultAsync(f => f.Id == id);
            if (rec == null) return NotFound();
            _storage.TryGetContentType(rec.FileName, out var contentType);
            var stream = _storage.OpenRead(rec.FilePath);
            return File(stream, contentType, rec.FileName);
        }
    }
}
