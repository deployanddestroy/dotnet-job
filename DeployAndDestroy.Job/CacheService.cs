using StackExchange.Redis;
using System.Text.Json;

namespace DeployAndDestroy.Job;

public class CacheService(IPokeApiClient apiClient, IConnectionMultiplexer redis, ILogger<CacheService> logger)
{
    public async Task Sync()
    {
        var pokemonList = await apiClient.GetPokemonsAsync();
        var keyPrefix = "Pokemon";

        if (!pokemonList.Results.Any()) return;

        // process 10 requests at a time
        var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = 10 };
        // init the db
        var db = redis.GetDatabase();

        await Parallel.ForEachAsync(pokemonList.Results, parallelOptions, async (item, token) =>
        {
            try
            {
                // Fetch the full details using the URL provided in the list
                var pokemon = await apiClient.GetPokemonByName(item.Name, token);

                if (pokemon != null)
                {
                    // Store in Redis with the "Pokemon:" prefix
                    string key = $"{keyPrefix}:{pokemon.Name}";
                    string json = JsonSerializer.Serialize(pokemon);

                    await db.StringSetAsync(key, json);
                    logger.LogInformation($"Cached: {pokemon.Name}");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Error fetching {item.Name}: {ex.Message}");
            }
        });

        // Only keep 5 messages in this stream
        await db.StreamAddAsync("pokemon-stream", "pokemon_sync", "complete", maxLength: 5, useApproximateMaxLength: true);
    }
}
