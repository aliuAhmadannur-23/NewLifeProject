using System.ComponentModel.DataAnnotations.Schema;
using Data.Entities;

namespace Data.Abstractions;

public interface ICreatedAuditable
{
    public Guid? CreatedByID { get; set; }
    [ForeignKey(nameof(CreatedByID))]
    public Admin CreatedBy { get; set; }
}