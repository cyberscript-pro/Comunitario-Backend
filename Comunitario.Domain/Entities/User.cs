using Comunitario.Domain.Common;

namespace Comunitario.Domain.Entities;

public class User : AggregateRoot<Guid>
{
    public User(): base(Guid.NewGuid())
    {}

    public User(Guid id) : base(id)
    {}
    
    public required string FullName { get; set; }
    public required string Username { get; set; }
    public required string Password { get; set; }   
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<PushToken> PushTokens { get; set; } = new List<PushToken>();
    public ICollection<Alert> Alerts { get; set; } = new List<Alert>();
    public bool IsNewUser { get; set; } = true;
    public bool IsAvailable { get; set; } = true;
}