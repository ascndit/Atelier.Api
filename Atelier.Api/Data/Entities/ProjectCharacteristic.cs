namespace Atelier.Api.Data.Entities;

public class ProjectCharacteristic
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int CharacteristicTypeId { get; set; }
    public string Value { get; set; } = string.Empty;

    public Project Project { get; set; } = null!;
    public CharacteristicType CharacteristicType { get; set; } = null!;
}