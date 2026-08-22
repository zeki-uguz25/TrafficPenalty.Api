using Microsoft.Extensions.DependencyInjection;

namespace TrafficPenalty.Persistence.Seeder;

public static class SeederServiceCollectionExtensions
{
    public static IServiceCollection AddSeeders(this IServiceCollection services)
    {
        services.AddScoped<ClaimSeeder>();
        services.AddScoped<ISeederStarter, SeederStarter>();

        return services;
    }
}
