using Atelier.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Data.Context;

public class AtelierDbContext(DbContextOptions<AtelierDbContext> options) : DbContext(options)
{
    public DbSet<Direction> Directions => Set<Direction>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectImage> ProjectImages => Set<ProjectImage>();
    public DbSet<CharacteristicType> CharacteristicTypes => Set<CharacteristicType>();
    public DbSet<ProjectCharacteristic> ProjectCharacteristics => Set<ProjectCharacteristic>();

    public DbSet<Work> Works => Set<Work>();
    public DbSet<WorkImage> WorkImages => Set<WorkImage>();

    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<RequestStatus> RequestStatuses => Set<RequestStatus>();
    public DbSet<CallbackRequest> CallbackRequests => Set<CallbackRequest>();

    public DbSet<Article> Articles => Set<Article>();
    public DbSet<Faq> Faqs => Set<Faq>();
    public DbSet<ContentBlock> ContentBlocks => Set<ContentBlock>();
    public DbSet<SiteContact> SiteContacts => Set<SiteContact>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AtelierDbContext).Assembly);
    }
}