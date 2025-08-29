using System;

namespace Presentation.Models;

public class SentimentResultViewModel
{
    public int Id { get; set; }
    public Models.SentimentResultViewModel Text { get; set; } = default!;
    public string Sentiment { get; set; } = default!;
     public DateTime CreatedAt { get; set; } = DateTime.Now;

}
