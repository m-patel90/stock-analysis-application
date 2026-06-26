using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockAnalysis.Api.Controllers;
using StockAnalysis.Api.Data;
using StockAnalysis.Api.Models;
using Xunit;

namespace StockAnalysis.Api.Tests
{
    public class WatchlistControllerTests
    {
        private ApplicationDbContext CreateDb()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            var db = new ApplicationDbContext(options);
            db.Database.EnsureCreated();
            return db;
        }

        [Fact]
        public async Task Add_List_Remove_Watchlist()
        {
            using var db = CreateDb();
            var controller = new WatchlistController(db);

            var result = await controller.Post(new WatchlistController.WatchlistPostDto("msft"));
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var item = Assert.IsType<WatchlistItem>(ok.Value);
            Assert.Equal("MSFT", item.Symbol);

            var listRes = await controller.Get();
            var ok2 = Assert.IsType<OkObjectResult>(listRes.Result);
            var items = Assert.IsType<List<WatchlistItem>>(ok2.Value);
            Assert.Single(items);

            var del = await controller.Delete("msft");
            Assert.IsType<NoContentResult>(del);

            var listRes2 = await controller.Get();
            var ok3 = Assert.IsType<OkObjectResult>(listRes2.Result);
            var items2 = Assert.IsType<List<WatchlistItem>>(ok3.Value);
            Assert.Empty(items2);
        }
    }
}
