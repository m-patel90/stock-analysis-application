using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockAnalysis.Api.Data;
using StockAnalysis.Api.Services;

namespace StockAnalysis.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StocksController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly QuoteService _quotes;
        public StocksController(ApplicationDbContext db, QuoteService quotes)
        {
            _db = db;
            _quotes = quotes;
        }

        [HttpGet("{symbol}/prices")]
        public async Task<IActionResult> GetPrices(string symbol, [FromQuery] string range = "1d")
        {
            symbol = (symbol ?? string.Empty).Trim().ToUpperInvariant();
            var data = await _quotes.GetPricesAsync(symbol, range);
            return Ok(data);
        }

        [HttpGet("{symbol}/fundamentals")]
        public async Task<IActionResult> GetFundamentals(string symbol)
        {
            symbol = (symbol ?? string.Empty).Trim().ToUpperInvariant();
            var items = await _db.FundamentalFiles.Where(f => f.Symbol == symbol)
                .OrderByDescending(f => f.UploadedAt)
                .Select(f => new { f.Id, f.Symbol, f.FileName, f.FileType, f.UploadedAt })
                .ToListAsync();
            return Ok(items);
        }

        [HttpPost("{symbol}/refresh")]
        public async Task<IActionResult> Refresh(string symbol)
        {
            symbol = (symbol ?? string.Empty).Trim().ToUpperInvariant();
            await _quotes.RefreshAsync(symbol);
            return Accepted();
        }
    }
}
