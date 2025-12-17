namespace DeployAndDestroy.Job.Models;

public class PokeApiOptions
{
    public string BaseUrl { get; set; } = "https://pokeapi.co/api";
    public int Version { get; set; } = 2;
}
