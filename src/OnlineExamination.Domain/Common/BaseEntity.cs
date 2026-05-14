namespace OnlineExamination.Domain.Common;

/// <summary>
/// Base class for ALL domain entities.
/// WHY: Every entity needs an ID and audit timestamps.
/// Having a base class avoids repeating these fields in every entity.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedAt { get; set; }
}
