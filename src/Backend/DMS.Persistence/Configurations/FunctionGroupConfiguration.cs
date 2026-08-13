using DMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DMS.Persistence.Configurations;

public sealed class FunctionGroupConfiguration : IEntityTypeConfiguration<FunctionGroup>
{
    public void Configure(EntityTypeBuilder<FunctionGroup> builder)
    {
        builder.ToTable("FunctionGroups");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => x.Code)
            .IsUnique();

        builder.HasMany(x => x.Menus)
            .WithOne(x => x.FunctionGroup)
            .HasForeignKey(x => x.FunctionGroupId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
