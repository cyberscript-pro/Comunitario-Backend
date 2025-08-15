using Comunitario.Domain.Common;

namespace Comunitario.Domain.Entities;

public class PushToken : AggregateRoot<Guid>
{
    public PushToken() : base(Guid.NewGuid())
    {}
    
    public PushToken(Guid id) : base(id)
    {}
    
    public required Guid UserId { get; set; }
    public required string Token { get; set; }
    public required DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? RevokedAt { get; set; }
    public User User { get; set; }
}