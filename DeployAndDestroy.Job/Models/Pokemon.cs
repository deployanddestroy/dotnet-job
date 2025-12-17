using System.Text.Json.Serialization;

namespace DeployAndDestroy.Job.Models;

public record Pokemon(int Id, string Name, int Height, int Weight)
{
    [JsonPropertyName("base_experience")]
    public int BaseExperience { get; set; }
}
