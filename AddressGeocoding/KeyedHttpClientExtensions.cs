using Microsoft.Extensions.DependencyInjection;

namespace AddressGeocoding;

public static class KeyedHttpClientExtensions
{
    public static IServiceCollection AddKeyedHttpClient<TService, TImplementation>(
        this IServiceCollection services,
        string key)
        where TService : class
        where TImplementation : class, TService
    {
        // Register a named HttpClient using the key
        services.AddHttpClient(key);

        // Register the implementation itself
        services.AddTransient<TImplementation>();

        // Register the keyed interface mapping
        services.AddKeyedTransient<TService>(key, (sp, _) =>
        {
            return sp.GetRequiredService<TImplementation>();
        });

        return services;
    }
}