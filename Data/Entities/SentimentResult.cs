namespace Data.Entities
{
    public class SentimentResult
    {
        public int Id { get; set; }
        public string Text { get; set; } = default!;
        public string Sentiment { get; set; } = default!;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
