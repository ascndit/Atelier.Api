namespace Atelier.Api.Data.Entities;

public class WorkImage
{
    public int Id { get; set; }
    public int WorkId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public bool IsMain { get; set; }
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Work Work { get; set; } = null!;
}