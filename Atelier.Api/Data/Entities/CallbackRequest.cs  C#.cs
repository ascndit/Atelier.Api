namespace Atelier.Api.Data.Entities;

public class CallbackRequest
{
    public int Id { get; set; }
    public int StatusId { get; set; }
    public int? DirectionId { get; set; }
    public int? ProjectId { get; set; }
    public int? AssignedAdminId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Comment { get; set; }
    public string? AdminNote { get; set; }
    public string? SourcePage { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public RequestStatus Status { get; set; } = null!;
    public Direction? Direction { get; set; }
    public Project? Project { get; set; }
    public Admin? AssignedAdmin { get; set; }
}