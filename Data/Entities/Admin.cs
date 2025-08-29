using Data.Abstractions;

namespace Data.Entities;

public class Admin : BaseEntity, IUpdatedDatetimeAt,IUpdatedAuditable
{
    public string UserName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public bool IsActive { get; set; }
    public string PasswordHash { get; set; } = default!;

    public Guid? UpdatedByID { get; set; }
    public Admin? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
