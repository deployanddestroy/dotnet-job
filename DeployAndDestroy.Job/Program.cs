global using DeployAndDestroy.Job;
global using DeployAndDestroy.Job.Models;
global using DeployAndDestroy.Job.HttpClients;
global using Serilog;
global using Microsoft.Extensions.Logging;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

IHost? host = default!;

using var log = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo
    .Console()
    .CreateLogger();

Log.Logger = log;
Log.Information("Starting DeployAndDestroy.Job");

try
{
    host = CustomHostBuilder.Build(args);
    await host.StartAsync().ConfigureAwait(false);

    using var scope = host.Services.CreateScope();

    var cacheService = scope.ServiceProvider.GetRequiredService<CacheService>();

    await cacheService.Sync();

} catch (HostAbortedException)
{
    // mute this since it throws when the job completes and host exits
}
catch (TaskCanceledException ex)
{
    Log.Error(ex, $"Error running DeployAndDestroy job: {ex.Message}");
} catch (Exception ex)
{
    Log.Fatal(ex, $"Critical error when running DeployAndDestroy job: {ex.Message}");
}