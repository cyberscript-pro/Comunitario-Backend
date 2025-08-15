using Comunitario.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Comunitario.Domain.Common;

public interface IRepository
{
    DbSet<User> Users { get; set; }
    DbSet<RefreshToken> RefreshTokens { get; set; }
    DbSet<PushToken> PushTokens { get; set; }
    DbSet<Alert> Alerts { get; set; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}