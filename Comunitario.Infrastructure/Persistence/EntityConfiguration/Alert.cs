using Comunitario.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Comunitario.Infrastructure.Persistence.EntityConfiguration;

public class AlertEntityConfiguration : IEntityTypeConfiguration<Alert>
{
    public void Configure(EntityTypeBuilder<Alert> builder)
    {
        builder.ToTable("Alerts");
        
        builder.HasKey(a => a.Id);
        
        builder.Property(a => a.Id)
            .HasColumnType("uuid");

        builder.Property(a => a.Title)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(a => a.Message)
            .IsRequired()
            .HasMaxLength(250);
        
        builder.Property(a => a.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();
        
        builder.HasOne(a => a.User)
            .WithMany(u => u.Alerts)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}