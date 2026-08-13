using DMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DMS.Persistence.Configurations;

public sealed class PositionDepartmentConfiguration : IEntityTypeConfiguration<PositionDepartment>
{
    public void Configure(EntityTypeBuilder<PositionDepartment> builder)
    {
        builder.ToTable("PositionDepartments");

        builder.HasKey(x => new { x.PositionId, x.DepartmentId });

        builder.HasOne(x => x.Position)
            .WithMany(x => x.PositionDepartments)
            .HasForeignKey(x => x.PositionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Department)
            .WithMany(x => x.PositionDepartments)
            .HasForeignKey(x => x.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.DepartmentId);
    }
}
