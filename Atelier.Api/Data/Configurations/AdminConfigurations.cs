using Atelier.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Atelier.Api.Data.Configurations;

public class AdminConfiguration : IEntityTypeConfiguration<Admin>
{
    public void Configure(EntityTypeBuilder<Admin> builder)
    {
        builder.ToTable("admins", t =>
        {
            t.HasCheckConstraint("ck_admins_role", "role IN ('superadmin', 'admin', 'manager')");
        });

        builder.Property(x => x.Email).HasMaxLength(255).IsRequired();
        builder.Property(x => x.PasswordHash).HasMaxLength(255).IsRequired();
        builder.Property(x => x.FullName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Role).HasMaxLength(50).HasDefaultValue("manager").IsRequired();
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(x => x.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.HasIndex(x => x.Email).IsUnique();
    }
}

public class RequestStatusConfiguration : IEntityTypeConfiguration<RequestStatus>
{
    public void Configure(EntityTypeBuilder<RequestStatus> builder)
    {
        builder.ToTable("request_statuses", t =>
        {
            t.HasCheckConstraint("ck_request_statuses_color_hex", "color_hex ~ '^#[0-9A-Fa-f]{6}$'");
        });

        builder.Property(x => x.Code).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Property(x => x.ColorHex).HasMaxLength(7);

        builder.HasIndex(x => x.Code).IsUnique();

        // Базовый справочник статусов попадёт прямо в первую миграцию
        builder.HasData(
            new RequestStatus { Id = 1, Code = "new", Name = "Новая", ColorHex = "#3B82F6", SortOrder = 1, IsFinal = false },
            new RequestStatus { Id = 2, Code = "in_progress", Name = "В работе", ColorHex = "#F59E0B", SortOrder = 2, IsFinal = false },
            new RequestStatus { Id = 3, Code = "completed", Name = "Завершена", ColorHex = "#10B981", SortOrder = 3, IsFinal = true },
            new RequestStatus { Id = 4, Code = "cancelled", Name = "Отменена", ColorHex = "#EF4444", SortOrder = 4, IsFinal = true }
        );
    }
}

public class CallbackRequestConfiguration : IEntityTypeConfiguration<CallbackRequest>
{
    public void Configure(EntityTypeBuilder<CallbackRequest> builder)
    {
        builder.ToTable("callback_requests");

        builder.Property(x => x.CustomerName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Phone).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(255);
        builder.Property(x => x.SourcePage).HasMaxLength(255);
        builder.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(x => x.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.HasIndex(x => x.StatusId);
        builder.HasIndex(x => x.CreatedAt).IsDescending();
        builder.HasIndex(x => x.AssignedAdminId);

        builder.HasOne(x => x.Status)
            .WithMany(x => x.CallbackRequests)
            .HasForeignKey(x => x.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Direction)
            .WithMany(x => x.CallbackRequests)
            .HasForeignKey(x => x.DirectionId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.Project)
            .WithMany(x => x.CallbackRequests)
            .HasForeignKey(x => x.ProjectId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.AssignedAdmin)
            .WithMany(x => x.AssignedRequests)
            .HasForeignKey(x => x.AssignedAdminId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}