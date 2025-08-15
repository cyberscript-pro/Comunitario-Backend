using Comunitario.Domain.Common;

namespace Comunitario.Domain.Entities;

public class Alert : AggregateRoot<Guid>
{
    public Alert() : base(Guid.NewGuid())
    {}

    public Alert(Guid id) : base(id)
    {}
    
    public required Guid UserId { get; set; }
    public required string Title { get; set; }
    public required string Message { get; set; }
    public required DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public User User { get; set; } = default!;
}