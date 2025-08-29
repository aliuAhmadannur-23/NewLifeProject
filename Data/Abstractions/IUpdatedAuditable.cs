using System.ComponentModel.DataAnnotations.Schema;
using Data.Entities;

namespace Data.Abstractions;

public interface IUpdatedAuditable
{
    public Guid? UpdatedByID { get; set; }
    [ForeignKey(nameof(UpdatedByID))]
    public Admin? UpdatedBy { get; set; }
}