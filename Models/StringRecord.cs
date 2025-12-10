namespace StringAnalyzerApi.Models
{
    public class StringRecord
    {
        public string Id { get; set; } = null!;         // sha256 hash
        public string Value { get; set; } = null!;
        public StringProperties Properties { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
