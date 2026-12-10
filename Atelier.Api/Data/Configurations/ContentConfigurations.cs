using Atelier.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Atelier.Api.Data.Configurations;

public class ArticleConfiguration : IEntityTypeConfiguration<Article>
{
    public void Configure(EntityTypeBuilder<Article> builder)
    {
        builder.ToTable("articles");

        builder.Property(x => x.Title).HasMaxLength(255).IsRequired();
        builder.Property(x => x.Slug).HasMaxLength(255).IsRequired();
        builder.Property(x => x.Excerpt).HasMaxLength(500);
        builder.Property(x => x.Content).IsRequired();
        builder.Property(x => x.CoverImageUrl).HasMaxLength(500);
        builder.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(x => x.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.HasIndex(x => x.Slug).IsUnique();
        builder.HasIndex(x => x.DirectionId);
        builder.HasIndex(x => new { x.IsPublished, x.PublishedAt })
            .IsDescending(false, true);

        builder.HasOne(x => x.Direction)
            .WithMany(x => x.Articles)
            .HasForeignKey(x => x.DirectionId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.Author)
            .WithMany(x => x.Articles)
            .HasForeignKey(x => x.AuthorId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public class FaqConfiguration : IEntityTypeConfiguration<Faq>
{
    public void Configure(EntityTypeBuilder<Faq> builder)
    {
        builder.ToTable("faq");

        builder.Property(x => x.Question).HasMaxLength(500).IsRequired();
        builder.Property(x => x.Answer).IsRequired();
        builder.Property(x => x.IsPublished).HasDefaultValue(true);
        builder.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(x => x.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.HasIndex(x => x.DirectionId);

        builder.HasOne(x => x.Direction)
            .WithMany(x => x.Faqs)
            .HasForeignKey(x => x.DirectionId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public class ContentBlockConfiguration : IEntityTypeConfiguration<ContentBlock>
{
    public void Configure(EntityTypeBuilder<ContentBlock> builder)
    {
        builder.ToTable("content_blocks");

        builder.Property(x => x.BlockKey).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(255);
        builder.Property(x => x.Content).IsRequired();
        builder.Property(x => x.ImageUrl).HasMaxLength(500);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.HasIndex(x => x.BlockKey).IsUnique();
    }
}

public class SiteContactConfiguration : IEntityTypeConfiguration<SiteContact>
{
    public void Configure(EntityTypeBuilder<SiteContact> builder)
    {
        builder.ToTable("site_contacts");

        builder.Property(x => x.Title).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Phone).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(255);
        builder.Property(x => x.Address).HasMaxLength(500).IsRequired();
        builder.Property(x => x.WorkingHours).HasMaxLength(255);
        builder.Property(x => x.Latitude).HasPrecision(9, 6);
        builder.Property(x => x.Longitude).HasPrecision(9, 6);
        builder.Property(x => x.SocialLinks)
            .HasColumnType("jsonb")
            .HasDefaultValueSql("'{}'::jsonb")
            .IsRequired();
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.UpdatedAt).HasDefaultValueSql("NOW()");

        // Только один основной офис
        builder.HasIndex(x => x.IsPrimary)
            .IsUnique()
            .HasDatabaseName("uq_site_contacts_primary")
            .HasFilter("is_primary = true");
    }
}