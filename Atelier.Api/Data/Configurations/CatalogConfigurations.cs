using Atelier.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Atelier.Api.Data.Configurations;

public class DirectionConfiguration : IEntityTypeConfiguration<Direction>
{
    public void Configure(EntityTypeBuilder<Direction> builder)
    {
        builder.ToTable("directions");

        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Slug).HasMaxLength(150).IsRequired();
        builder.Property(x => x.ImageUrl).HasMaxLength(500);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(x => x.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.HasIndex(x => x.Slug).IsUnique();
    }
}

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("categories");

        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Slug).HasMaxLength(150).IsRequired();
        builder.Property(x => x.ImageUrl).HasMaxLength(500);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(x => x.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.HasIndex(x => x.Slug).IsUnique();
        builder.HasIndex(x => x.DirectionId);

        builder.HasOne(x => x.Direction)
            .WithMany(x => x.Categories)
            .HasForeignKey(x => x.DirectionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("projects", t =>
        {
            t.HasCheckConstraint("ck_projects_price_from", "price_from >= 0");
            t.HasCheckConstraint("ck_projects_production_days", "production_days > 0");
        });

        builder.Property(x => x.Title).HasMaxLength(255).IsRequired();
        builder.Property(x => x.Slug).HasMaxLength(255).IsRequired();
        builder.Property(x => x.ShortDescription).HasMaxLength(500);
        builder.Property(x => x.PriceFrom).HasPrecision(12, 2);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(x => x.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.HasIndex(x => x.Slug).IsUnique();
        builder.HasIndex(x => x.CategoryId);
        builder.HasIndex(x => new { x.IsActive, x.IsFeatured });

        builder.HasOne(x => x.Category)
            .WithMany(x => x.Projects)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ProjectImageConfiguration : IEntityTypeConfiguration<ProjectImage>
{
    public void Configure(EntityTypeBuilder<ProjectImage> builder)
    {
        builder.ToTable("project_images");

        builder.Property(x => x.ImageUrl).HasMaxLength(500).IsRequired();
        builder.Property(x => x.AltText).HasMaxLength(255);
        builder.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");

        builder.HasIndex(x => x.ProjectId);
        // Частичный уникальный индекс: не более одного главного фото на проект
        builder.HasIndex(x => x.ProjectId)
            .IsUnique()
            .HasDatabaseName("uq_project_images_main")
            .HasFilter("is_main = true");

        builder.HasOne(x => x.Project)
            .WithMany(x => x.Images)
            .HasForeignKey(x => x.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class CharacteristicTypeConfiguration : IEntityTypeConfiguration<CharacteristicType>
{
    public void Configure(EntityTypeBuilder<CharacteristicType> builder)
    {
        builder.ToTable("characteristic_types");

        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Unit).HasMaxLength(50);

        builder.HasIndex(x => new { x.DirectionId, x.Name }).IsUnique();

        builder.HasOne(x => x.Direction)
            .WithMany(x => x.CharacteristicTypes)
            .HasForeignKey(x => x.DirectionId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public class ProjectCharacteristicConfiguration : IEntityTypeConfiguration<ProjectCharacteristic>
{
    public void Configure(EntityTypeBuilder<ProjectCharacteristic> builder)
    {
        builder.ToTable("project_characteristics");

        builder.Property(x => x.Value).HasMaxLength(255).IsRequired();

        builder.HasIndex(x => new { x.ProjectId, x.CharacteristicTypeId }).IsUnique();
        builder.HasIndex(x => x.CharacteristicTypeId);

        builder.HasOne(x => x.Project)
            .WithMany(x => x.Characteristics)
            .HasForeignKey(x => x.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.CharacteristicType)
            .WithMany(x => x.ProjectCharacteristics)
            .HasForeignKey(x => x.CharacteristicTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}