using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StackExchange.Redis;

namespace DeployAndDestroy.Job;

public class CustomHostBuilder
{
    public static IHost Build(string[] args)
    {
        var builder = Host.CreateDefaultBuilder(args);

        AddConfiguration(builder, args);
        AddLogging(builder, args);
        AddServices(builder, args);

        builder.UseConsoleLifetime();
        
        return builder.Build();
    }

    private static void AddConfiguration(IHostBuilder hostBuilder, string[] args) => 
        hostBuilder.ConfigureAppConfiguration((context, builder) =>
    {
        // Add a custom configuration source here
    });

    private static void AddLogging(IHostBuilder hostBuilder, string[] args) =>
        hostBuilder.ConfigureLogging((context, builder) =>
        {
            builder.ClearProviders();
            builder.Services.AddSerilog((services, config) =>
            {
                config
                    .ReadFrom.Configuration(context.Configuration)
                    .ReadFrom.Services(services)
                    .Enrich.FromLogContext()
                    .WriteTo.Console();
            });
        });

    private static void AddServices(IHostBuilder hostBuilder, string[] args) =>
        hostBuilder.ConfigureServices((context, services) =>
        {
            AddRedis(context, services);

            // Add PokeApi http client
            services.AddHttpClient<IPokeApiClient, PokeApiClient>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(30);
            });

            // Add the service that actually does the work
            services.AddScoped<CacheService>();
        });

    private static void AddRedis(HostBuilderContext context, IServiceCollection services)
    {
        // Get options from config
        var redisOptions = context.Configuration.GetSection("Redis").Get<RedisOptions>();
        // Exit early if required stuff is null
        if (string.IsNullOrWhiteSpace(redisOptions?.Host)) throw new ArgumentNullException(nameof(redisOptions.Host));

        var multiplexer = ConnectionMultiplexer.Connect(new ConfigurationOptions
        {
            EndPoints =
                    {
                        { redisOptions.Host ?? "localhost", redisOptions.Port }
                    },
            KeepAlive = 180,
            Password = redisOptions.Password,
            Ssl = redisOptions.Ssl
        });

        services.AddSingleton<IConnectionMultiplexer>(multiplexer);
    }
}
