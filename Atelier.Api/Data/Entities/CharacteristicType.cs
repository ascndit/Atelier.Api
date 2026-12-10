namespace Atelier.Api.Data.Entities;

public class CharacteristicType
{
    public int Id { get; set; }
    public int? DirectionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Unit { get; set; }
    public int SortOrder { get; set; }

    public Direction? Direction { get; set; }
    public ICollection<ProjectCharacteristic> ProjectCharacteristics { get; set; } = [];
}