namespace DeployAndDestroy.Job.Models;

public class RedisOptions
{
    public required string Host { get; set; }
    public int Port { get; set; } = 6379;
    public string? Password { get; set; }
    public bool Ssl { get; set; } = false;
    public required string StreamName { get; set; }
}
