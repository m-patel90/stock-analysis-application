using Microsoft.EntityFrameworkCore;
using StockAnalysis.Api.Models;

namespace StockAnalysis.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<WatchlistItem> WatchlistItems => Set<WatchlistItem>();
        public DbSet<FundamentalFile> FundamentalFiles => Set<FundamentalFile>();
        public DbSet<Stock> Stocks => Set<Stock>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<WatchlistItem>()
                .HasIndex(w => w.Symbol)
                .IsUnique();
            modelBuilder.Entity<WatchlistItem>()
                .Property(w => w.Symbol)
                .HasMaxLength(16);
            modelBuilder.Entity<FundamentalFile>()
                .Property(f => f.Symbol)
                .HasMaxLength(16);
            modelBuilder.Entity<Stock>()
                .HasIndex(s => s.Symbol)
                .IsUnique();
            modelBuilder.Entity<Stock>()
                .Property(s => s.Symbol)
                .HasMaxLength(16);
        }
    }
}
