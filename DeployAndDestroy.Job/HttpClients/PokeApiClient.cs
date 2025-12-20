using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;

namespace DeployAndDestroy.Job.HttpClients;

public interface IPokeApiClient
{
    Task<PokeApiListResult<Pokemon>> GetPokemonsAsync();
    Task<Pokemon?> GetPokemonByName(string name, CancellationToken token);
}

public class PokeApiClient : IPokeApiClient
{
    private HttpClient _client;
    private ILogger<PokeApiClient> _logger;

    public PokeApiClient(HttpClient client, IConfiguration config, ILogger<PokeApiClient> logger)
    {
        var apiUrl = config.GetSection("PokeApi").Get<PokeApiOptions>();
        client.BaseAddress = new Uri(apiUrl!.BaseUrl + "/v" + apiUrl.Version);

        _client = client;
        _logger = logger;
    }

    public async Task<Pokemon?> GetPokemonByName(string name, CancellationToken token)
    {
        var response = await _client.GetFromJsonAsync<Pokemon>($"v2/pokemon/{name}", new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        }, token);
        return response;
    }

    public async Task<PokeApiListResult<Pokemon>> GetPokemonsAsync()
    {
        var results = new PokeApiListResult<Pokemon>([], null, null);

        try
        {
            var response = await _client.GetFromJsonAsync<PokeApiListResult<Pokemon>>("v2/pokemon", new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
            });
            if (response != null) results = response;
        } catch (JsonException ex)
        {
            _logger.LogError(ex, $"Error when deserializing PokeApi result: {ex.Message}");
        } catch (TimeoutException ex)
        {
            _logger.LogError(ex, $"Error when connecting to PokeApi: {ex.Message}");
        } catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, $"Error when retrieving Pokemon from PokeApi: {ex.Message}");
        } catch (Exception ex)
        {
            _logger.LogCritical(ex, $"Unknown error caught when retrieving Pokemon from PokeApi: {ex.Message}");
        }

        return results;
    }
}
