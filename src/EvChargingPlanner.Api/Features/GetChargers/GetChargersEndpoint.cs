namespace EvChargingPlanner.Api.Features.GetChargers;

public static class GetChargersEndpoint
{
    public static IServiceCollection AddGetChargers(this IServiceCollection services)
    {
        services.AddScoped<GetChargers>();

        return services;
    }

    public static void MapGetChargers(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/chargers", (GetChargers query, CancellationToken cancellationToken) =>
            query.Handle(cancellationToken)).WithTags("Chargers")
            .WithSummary("List chargers and their locations.");
    }
}
