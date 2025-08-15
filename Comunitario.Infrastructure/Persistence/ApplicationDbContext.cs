using Comunitario.Domain.Common;
using Comunitario.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Comunitario.Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options), IRepository
{
    public DbSet<User> Users { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<PushToken> PushTokens { get; set; }
    public DbSet<Alert> Alerts { get; set; }
}