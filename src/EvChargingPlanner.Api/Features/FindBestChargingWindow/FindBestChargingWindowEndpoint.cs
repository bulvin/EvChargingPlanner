using EvChargingPlanner.Api.Services.CarbonIntensity;
using FluentValidation;

namespace EvChargingPlanner.Api.Features.FindBestChargingWindow;

public record FindBestChargingWindowRequest(int ChargingHours);

public static class FindBestChargingWindowEndpoint
{
    public static IServiceCollection AddFindBestChargingWindow(this IServiceCollection services)
    {
        services.AddScoped<FindBestChargingWindow>();
        services.AddScoped<IValidator<FindBestChargingWindowRequest>, FindBestChargingWindowValidator>();
        return services;
    }

    public static void MapFindBestChargingWindow(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/best-charging-window", async Task<IResult> ([AsParameters] FindBestChargingWindowRequest request, FindBestChargingWindow query, IValidator<FindBestChargingWindowRequest> validator, CancellationToken cancellationToken = default) =>
        {
            var validation = await validator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
                return Results.ValidationProblem(validation.ToDictionary());
            
            var result = await query.Handle(request.ChargingHours, cancellationToken);
            return result switch
            {
                BestChargingWindowResponse window => Results.Ok(window),
                CarbonIntensityErrorResponse errorResponse => Results.Problem(
                    statusCode: errorResponse.StatusCode == System.Net.HttpStatusCode.BadRequest
                        ? StatusCodes.Status400BadRequest
                        : StatusCodes.Status502BadGateway,
                    title: errorResponse.Error.Code,
                    detail: errorResponse.Error.Message),
                ChargingWindowUnavailable error => Results.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: ChargingWindowUnavailable.Title,
                    detail: error.Description),
                CarbonIntensityUnavailable error => Results.Problem(
                    statusCode: StatusCodes.Status502BadGateway,
                    title: CarbonIntensityUnavailable.Title,
                    detail: error.Description)
            };
        })
            .WithTags("Energy")
            .WithSummary("Find the cleanest continuous charging window for a duration of 1–6 hours.")
            .Produces<BestChargingWindowResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status502BadGateway);
    }
}
