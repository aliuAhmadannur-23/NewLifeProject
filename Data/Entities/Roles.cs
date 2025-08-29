
using Data.Abstractions;

namespace Data.Entities;

public class Role : IUpdatedDatetimeAt
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public DateTime?
    UpdatedAt
    { get; set; }
    public string UpdatedBy { get; set; } = default!;
}