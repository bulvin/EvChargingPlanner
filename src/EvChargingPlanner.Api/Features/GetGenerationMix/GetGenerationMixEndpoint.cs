using EvChargingPlanner.Api.Services.CarbonIntensity;

namespace EvChargingPlanner.Api.Features.GetGenerationMix;

public static class GetGenerationMixEndpoint
{
    public static IServiceCollection AddGetGenerationMix(this IServiceCollection services)
    {
        services.AddScoped<GetGenerationMix>();

        return services;
    }

    public static void MapGetGenerationMix(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/generation-mix", async Task<IResult> (GetGenerationMix query, CancellationToken cancellationToken = default) =>
        {
            var generation = await query.Handle(cancellationToken);

            return generation switch
            {
                GetGenerationMixResponse result => Results.Ok(result),
                CarbonIntensityErrorResponse errorResponse => Results.Problem(
                    statusCode: errorResponse.StatusCode == System.Net.HttpStatusCode.BadRequest
                        ? StatusCodes.Status400BadRequest
                        : StatusCodes.Status502BadGateway,
                    title: errorResponse.Error.Code,
                    detail: errorResponse.Error.Message),
                CarbonIntensityUnavailable error => Results.Problem(
                    statusCode: StatusCodes.Status502BadGateway,
                    title: CarbonIntensityUnavailable.Title,
                    detail: error.Description)
            };
        })
            .WithTags("Energy")
            .WithSummary("Get daily energy mix averages for today and the next two days.")
            .Produces<GetGenerationMixResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status502BadGateway);
    }
}
