using System.Collections.Concurrent;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StockAnalysis.Api.Data;
using StockAnalysis.Api.Hubs;

namespace StockAnalysis.Api.Services
{
    public class QuoteSimulatorOptions
    {
        public int TickIntervalMs { get; set; } = 1500;
        public int WatchlistRefreshSeconds { get; set; } = 10;
    }

    public class QuoteService : BackgroundService
    {
        private readonly IServiceProvider _sp;
        private readonly IHubContext<QuotesHub> _hub;
        private readonly ILogger<QuoteService> _logger;
        private readonly QuoteSimulatorOptions _options;
        private readonly ConcurrentDictionary<string, SymbolState> _states = new(StringComparer.OrdinalIgnoreCase);
        private DateTime _lastWatchlistRefresh = DateTime.MinValue;
        private List<string> _watchSymbols = new();

        public QuoteService(IServiceProvider sp, IHubContext<QuotesHub> hub, ILogger<QuoteService> logger, IOptionsMonitor<QuoteSimulatorOptions> options)
        {
            _sp = sp;
            _hub = hub;
            _logger = logger;
            _options = options.CurrentValue;
        }

        public record Candle(DateTime t, decimal o, decimal h, decimal l, decimal c, long v);

        private class SymbolState
        {
            public decimal Price { get; set; }
            public List<Candle> Candles { get; } = new();
            public DateTime CurrentCandleTime { get; set; }
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await RefreshWatchlistIfDue(stoppingToken);
                    await TickAll(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Quote loop error");
                }
                await Task.Delay(_options.TickIntervalMs, stoppingToken);
            }
        }

        private async Task RefreshWatchlistIfDue(CancellationToken ct)
        {
            if ((DateTime.UtcNow - _lastWatchlistRefresh).TotalSeconds < _options.WatchlistRefreshSeconds) return;
            _lastWatchlistRefresh = DateTime.UtcNow;
            using var scope = _sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            _watchSymbols = await db.WatchlistItems.Select(w => w.Symbol).ToListAsync(ct);
            foreach (var sym in _watchSymbols)
            {
                _states.TryAdd(sym, new SymbolState
                {
                    Price = Random.Shared.Next(50, 300),
                    CurrentCandleTime = AlignToMinute(DateTime.UtcNow)
                });
            }
        }

        private static DateTime AlignToMinute(DateTime t)
        {
            return new DateTime(t.Year, t.Month, t.Day, t.Hour, t.Minute, 0, DateTimeKind.Utc);
        }

        private async Task TickAll(CancellationToken ct)
        {
            foreach (var sym in _watchSymbols)
            {
                var state = _states.GetOrAdd(sym, _ => new SymbolState { Price = Random.Shared.Next(50, 300), CurrentCandleTime = AlignToMinute(DateTime.UtcNow) });
                var change = (decimal)(Random.Shared.NextDouble() - 0.5) * 0.5m;
                state.Price = Math.Max(1m, state.Price + change);
                var now = DateTime.UtcNow;
                await _hub.Clients.Group($"SYM:{sym}").SendAsync("priceTick", new { symbol = sym, t = now, price = Math.Round(state.Price, 2) }, ct);

                // Candle aggregation (1m candles)
                var candleTime = AlignToMinute(now);
                if (state.Candles.Count == 0 || candleTime > state.CurrentCandleTime)
                {
                    // finalize previous candle if exists
                    if (state.Candles.Count > 0)
                    {
                        var last = state.Candles[^1];
                        await _hub.Clients.Group($"SYM:{sym}").SendAsync("candleUpdate", new { symbol = sym, t = last.t, o = last.o, h = last.h, l = last.l, c = last.c, v = last.v }, ct);
                    }
                    // start new candle
                    state.CurrentCandleTime = candleTime;
                    state.Candles.Add(new Candle(candleTime, state.Price, state.Price, state.Price, state.Price, Random.Shared.Next(1000, 5000)));
                }
                else
                {
                    var idx = state.Candles.Count - 1;
                    var c = state.Candles[idx];
                    var h = Math.Max(c.h, state.Price);
                    var l = Math.Min(c.l, state.Price);
                    state.Candles[idx] = c with { h = h, l = l, c = state.Price };
                }
            }
        }

        public Task<object> GetPricesAsync(string symbol, string range)
        {
            symbol = (symbol ?? string.Empty).Trim().ToUpperInvariant();
            var state = _states.GetOrAdd(symbol, _ => new SymbolState { Price = Random.Shared.Next(50, 300), CurrentCandleTime = AlignToMinute(DateTime.UtcNow) });
            // seed some candles if empty
            if (state.Candles.Count == 0)
            {
                var baseTime = AlignToMinute(DateTime.UtcNow).AddMinutes(-60);
                var price = state.Price;
                for (int i = 0; i < 60; i++)
                {
                    price = Math.Max(1m, price + (decimal)(Random.Shared.NextDouble() - 0.5));
                    state.Candles.Add(new Candle(baseTime.AddMinutes(i), price, price + 1, price - 1, price, Random.Shared.Next(1000, 5000)));
                }
                state.CurrentCandleTime = AlignToMinute(DateTime.UtcNow);
            }
            var candles = state.Candles.Select(c => new { t = c.t, o = c.o, h = c.h, l = c.l, c = c.c, v = c.v }).ToList();
            var lastPrice = state.Price;
            return Task.FromResult<object>(new { symbol, range, candles, lastPrice });
        }

        public Task RefreshAsync(string symbol)
        {
            // In simulator, just emit a tick immediately
            return _hub.Clients.Group($"SYM:{symbol}").SendAsync("priceTick", new { symbol = symbol.ToUpperInvariant(), t = DateTime.UtcNow, price = _states.GetOrAdd(symbol.ToUpperInvariant(), _ => new SymbolState { Price = Random.Shared.Next(50, 300), CurrentCandleTime = AlignToMinute(DateTime.UtcNow) }).Price });
        }
    }
}
