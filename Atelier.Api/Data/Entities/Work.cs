namespace Atelier.Api.Data.Entities;

public class Work
{
    public int Id { get; set; }
    public int DirectionId { get; set; }
    public int? ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ClientReview { get; set; }
    public string? Location { get; set; }
    public DateOnly? CompletedDate { get; set; }
    public bool IsPublished { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Direction Direction { get; set; } = null!;
    public Project? Project { get; set; }
    public ICollection<WorkImage> Images { get; set; } = [];
}