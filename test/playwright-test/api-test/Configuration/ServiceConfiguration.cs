using Microsoft.Extensions.DependencyInjection;
using quizzler.api.test.Clients;

namespace quizzler.api.test.Configuration;

public static class ServiceConfiguration
{
    private const string BaseUrl = "https://restful-booker.herokuapp.com";

    private static readonly Lazy<ServiceProvider> provider = new(BuildProvider);

    public static T GetService<T>() where T : notnull
        => provider.Value.GetRequiredService<T>();

    public static IEnumerable<object[]> FixtureArgs
        => [[GetService<BookingClient>()]];

    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();

        services.AddHttpClient<BookingClient>(c =>
            c.BaseAddress = new Uri(BaseUrl));

        return services.BuildServiceProvider();
    }
}
