using Comunitario.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Comunitario.Infrastructure.Persistence.EntityConfiguration;

public class PushTokenEntityConfiguration : IEntityTypeConfiguration<PushToken>
{
    public void Configure(EntityTypeBuilder<PushToken> builder)
    {
        builder.ToTable("PushTokens");
        
        builder.HasKey(p => p.Id);
        
        builder.Property(p => p.Id)
            .HasColumnType("uuid");
        
        builder.Property(r => r.Token)
            .IsRequired();
        
        builder.Property(r => r.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();
        
        builder.Property(r => r.RevokedAt)
            .HasColumnName("revoked_at");
        
        builder.HasOne(p => p.User)
            .WithMany(u => u.PushTokens)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}