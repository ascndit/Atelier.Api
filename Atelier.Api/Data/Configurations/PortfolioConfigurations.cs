using Atelier.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Atelier.Api.Data.Configurations;

public class WorkConfiguration : IEntityTypeConfiguration<Work>
{
    public void Configure(EntityTypeBuilder<Work> builder)
    {
        builder.ToTable("works");

        builder.Property(x => x.Title).HasMaxLength(255).IsRequired();
        builder.Property(x => x.Slug).HasMaxLength(255).IsRequired();
        builder.Property(x => x.Location).HasMaxLength(255);
        builder.Property(x => x.IsPublished).HasDefaultValue(true);
        builder.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(x => x.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.HasIndex(x => x.Slug).IsUnique();
        builder.HasIndex(x => x.DirectionId);
        builder.HasIndex(x => x.ProjectId);
        builder.HasIndex(x => new { x.IsPublished, x.CompletedDate })
            .IsDescending(false, true);

        builder.HasOne(x => x.Direction)
            .WithMany(x => x.Works)
            .HasForeignKey(x => x.DirectionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Project)
            .WithMany(x => x.Works)
            .HasForeignKey(x => x.ProjectId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public class WorkImageConfiguration : IEntityTypeConfiguration<WorkImage>
{
    public void Configure(EntityTypeBuilder<WorkImage> builder)
    {
        builder.ToTable("work_images");

        builder.Property(x => x.ImageUrl).HasMaxLength(500).IsRequired();
        builder.Property(x => x.AltText).HasMaxLength(255);
        builder.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");

        builder.HasIndex(x => x.WorkId);
        // Частичный уникальный индекс: не более одного главного фото на выполненную работу
        builder.HasIndex(x => x.WorkId)
            .IsUnique()
            .HasDatabaseName("uq_work_images_main")
            .HasFilter("is_main = true");

        builder.HasOne(x => x.Work)
            .WithMany(x => x.Images)
            .HasForeignKey(x => x.WorkId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}