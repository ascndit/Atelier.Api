namespace Atelier.Api.Data.Entities;

public class Direction
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Category> Categories { get; set; } = [];
    public ICollection<CharacteristicType> CharacteristicTypes { get; set; } = [];
    public ICollection<Work> Works { get; set; } = [];
    public ICollection<Article> Articles { get; set; } = [];
    public ICollection<Faq> Faqs { get; set; } = [];
    public ICollection<CallbackRequest> CallbackRequests { get; set; } = [];
}