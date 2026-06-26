using Microsoft.AspNetCore.SignalR;

namespace StockAnalysis.Api.Hubs
{
    public class QuotesHub : Hub
    {
        public async Task JoinSymbol(string symbol)
        {
            symbol = (symbol ?? string.Empty).Trim().ToUpperInvariant();
            await Groups.AddToGroupAsync(Context.ConnectionId, $"SYM:{symbol}");
        }

        public async Task LeaveSymbol(string symbol)
        {
            symbol = (symbol ?? string.Empty).Trim().ToUpperInvariant();
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"SYM:{symbol}");
        }
    }
}
