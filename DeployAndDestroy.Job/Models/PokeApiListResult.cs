namespace DeployAndDestroy.Job.Models;

public record PokeApiListResult<T>(T[] Results, string? Next, string? Previous, int Count = 0);
