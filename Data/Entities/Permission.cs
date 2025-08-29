using Data.Abstractions;

namespace Data.Entities;

public class Permission : BaseEntity, IUpdatedDatetimeAt
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;

    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; } = default!;
}