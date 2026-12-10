namespace Atelier.Api.Data.Entities;

public class Project
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string? Description { get; set; }
    public decimal? PriceFrom { get; set; }
    public int? ProductionDays { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Category Category { get; set; } = null!;
    public ICollection<ProjectImage> Images { get; set; } = [];
    public ICollection<ProjectCharacteristic> Characteristics { get; set; } = [];
    public ICollection<Work> Works { get; set; } = [];
    public ICollection<CallbackRequest> CallbackRequests { get; set; } = [];
}