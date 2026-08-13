using DMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DMS.Persistence.Configurations;

public sealed class PositionBranchConfiguration : IEntityTypeConfiguration<PositionBranch>
{
    public void Configure(EntityTypeBuilder<PositionBranch> builder)
    {
        builder.ToTable("PositionBranches");

        builder.HasKey(x => new { x.PositionId, x.BranchId });

        builder.HasOne(x => x.Position)
            .WithMany(x => x.PositionBranches)
            .HasForeignKey(x => x.PositionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Branch)
            .WithMany(x => x.PositionBranches)
            .HasForeignKey(x => x.BranchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.BranchId);
    }
}
