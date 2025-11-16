using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrainComponentManagement.Domain.Entities;

namespace TrainComponentManagement.Infrastructure.Data.Configurations;

public class ComponentConfiguration : IEntityTypeConfiguration<Component>
{
    public void Configure(EntityTypeBuilder<Component> builder)
    {
        builder.ToTable("Components");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.UniqueNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.CanAssignQuantity)
            .IsRequired();

        builder.Property(x => x.Quantity)
            .IsRequired(false);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .IsRequired(false);

        builder.HasIndex(x => x.UniqueNumber)
            .IsUnique()
            .HasDatabaseName("IX_Components_UniqueNumber");

        builder.HasIndex(x => x.Name)
            .HasDatabaseName("IX_Components_Name");

        builder.HasIndex(x => new { x.Name, x.CanAssignQuantity })
            .HasDatabaseName("IX_Components_Name_CanAssignQuantity");
    }
}


