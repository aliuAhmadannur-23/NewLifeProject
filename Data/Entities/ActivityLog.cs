using Data.Abstractions;

namespace Data.Entities;

public class ActivityLog : BaseEntity
{
    public Guid? UserId { get; set; }
    public User User { get; set; } = default!;
    public string Module { get; set; } = default!;
    public string Action { get; set; } = default!;
    public string? Message { get; set; }
}

