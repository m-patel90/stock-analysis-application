using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockAnalysis.Api.Data;
using StockAnalysis.Api.Models;

namespace StockAnalysis.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WatchlistController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public WatchlistController(ApplicationDbContext db) { _db = db; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WatchlistItem>>> Get()
        {
            var items = await _db.WatchlistItems.OrderBy(w => w.CreatedAt).ToListAsync();
            return Ok(items);
            
        }

        public record WatchlistPostDto(string symbol);

        [HttpPost]
        public async Task<ActionResult<WatchlistItem>> Post([FromBody] WatchlistPostDto dto)
        {
            var symbol = (dto.symbol ?? string.Empty).Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(symbol)) return BadRequest("Symbol required");
            var existing = await _db.WatchlistItems.FirstOrDefaultAsync(w => w.Symbol == symbol);
            if (existing == null)
            {
                existing = new WatchlistItem { Symbol = symbol, CreatedAt = DateTime.UtcNow };
                _db.WatchlistItems.Add(existing);
                await _db.SaveChangesAsync();
            }
            return Ok(existing);
        }

        [HttpDelete("{symbol}")]
        public async Task<IActionResult> Delete(string symbol)
        {
            symbol = (symbol ?? string.Empty).Trim().ToUpperInvariant();
            var existing = await _db.WatchlistItems.FirstOrDefaultAsync(w => w.Symbol == symbol);
            if (existing == null) return NotFound();
            _db.WatchlistItems.Remove(existing);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
