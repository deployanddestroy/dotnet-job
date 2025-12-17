# DeployAndDestroy.Job

DeployAndDestroy.Job is a small .NET background job that fetches data from the PokeAPI and caches it for fast lookup. It is implemented as a console-hosted worker using the project's custom host builder and a simple cache service. The project includes a typed HTTP client for the PokeAPI and model classes representing API responses and configuration options.

**What it does**
- **Fetches Pokemon data:** Uses the HTTP client in `HttpClients/PokeApiClient.cs` to call the PokeAPI and retrieve lists or details.
- **Caches results:** Uses `CacheService.cs` (backed by Redis via configuration in `Models/RedisOptions.cs`) to store API responses and reduce repeated remote requests.
- **Runs as a background job:** The startup is wired in `Program.cs` with a `CustomHostBuilder.cs` to configure logging, options, and services.

**Project structure**
- `DeployAndDestroy.Job/`: main project folder and entry point.
- `HttpClients/PokeApiClient.cs`: typed HTTP client that talks to the PokeAPI.
- `CacheService.cs`: caching abstraction used by the job.
- `Models/`: contains `PokeApiListResult.cs`, `PokeApiOptions.cs`, `Pokemon.cs`, and `RedisOptions.cs` used by the client and configuration binding.
- `CustomHostBuilder.cs`: host configuration helpers used by `Program.cs`.

**Configuration**
- The project reads settings from `appsettings.json` and environment-specific variants (`appsettings.Development.json`, `appsettings.Production.json`).
- Key configuration sections (bound to POCOs in `Models/`) include:
  - `PokeApiOptions` — configuration for the PokeAPI client (base URL, timeouts, etc.).
  - `RedisOptions` — connection information for the Redis cache.

Example minimal `appsettings.json` snippet (adapt to your environment):

```json
{
  "PokeApiOptions": {
    "BaseUrl": "https://pokeapi.co/api/v2/"
  },
  "RedisOptions": {
    "Configuration": "localhost:6379",
    "InstanceName": "DeployAndDestroy"
  }
}
```

**Build & run**
- Build the project:

```bash
dotnet build ./DeployAndDestroy.Job/DeployAndDestroy.Job.csproj
```

- Run from the project folder:

```bash
dotnet run --project ./DeployAndDestroy.Job/DeployAndDestroy.Job.csproj
```

- Set the environment (optional):

```bash
set ASPNETCORE_ENVIRONMENT=Development
```

**Notes & next steps**
- Check `appsettings.*.json` to configure API and Redis settings before running.