namespace StockAnalysis.Api.Models
{
    public class FundamentalFile
    {
        public int Id { get; set; }
        public string Symbol { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string? FileType { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        public string? MetadataJson { get; set; }
    }
}
