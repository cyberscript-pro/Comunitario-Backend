using Comunitario.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Comunitario.Infrastructure.Persistence.EntityConfiguration;

public class RefreshTokenEntityConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshToken");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .HasColumnName("uuid");

        builder.Property(r => r.Token)
            .IsRequired();
        
        builder.Property(r => r.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();
        
        builder.Property(r => r.ExpiresAt)
            .HasColumnName("expires_at")
            .IsRequired();
        
        builder.Property(r => r.RevokedAt)
            .HasColumnName("revoked_at");
        
        builder.HasOne(r => r.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}