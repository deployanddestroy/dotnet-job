using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace DeployAndDestroy.Job;

public class CacheService(IPokeApiClient apiClient, IDistributedCache distributedCache, ILogger<CacheService> logger)
{
    public async Task Sync()
    {
        var pokemonResults = await apiClient.GetPokemonsAsync();

        foreach(var p in pokemonResults.Results)
        {
            distributedCache.SetString(p.Name, JsonSerializer.Serialize(p));
        }
    }
}
