using Data.Enums;

namespace Data.Entities
{
    public class EmailLog
    {
        public Guid Id { get; set; }
        public string Recipient { get; set; } = string.Empty;
        public EmailType EmailType { get; set; }
        public bool Success { get; set; }
        public DateTime Timestamp { get; set; }
        public string? ErrorMessage { get; set; }
    }
}