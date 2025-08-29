namespace Data.Abstractions;

public abstract class BaseEntity : ICreatedDatetimeAt
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
