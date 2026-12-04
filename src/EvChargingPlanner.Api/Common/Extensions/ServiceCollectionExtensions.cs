namespace EvChargingPlanner.Api.Common.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddOpenApiWithAuth(this IServiceCollection services)
    {
        services.AddOpenApi(options => options.AddDocumentTransformer<BearerSecuritySchemeTransformer>());

        return services;
    }
    
}