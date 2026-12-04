using System.Net;
using System.Text.Json.Serialization;

namespace EvChargingPlanner.Api.Services.CarbonIntensity;

public union GenerationFetchResult(GenerationResponse, CarbonIntensityErrorResponse, CarbonIntensityUnavailable);

public record GenerationResponse([property: JsonPropertyName("data")] IReadOnlyList<Generation> Generations);

public record Generation(DateTimeOffset From, DateTimeOffset To, IReadOnlyList<GenerationMix> GenerationMix);

public record GenerationMix(string Fuel, decimal Perc);

public record CarbonIntensityErrorResponse(
    [property: JsonPropertyName("error")] CarbonIntensityError Error)
{
    [JsonIgnore]
    public HttpStatusCode? StatusCode { get; init; }
}

public record CarbonIntensityError(
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("message")] string Message);

public record CarbonIntensityUnavailable
{
    public const string Title = "Carbon intensity service unavailable";
    public string Description => "Generation data could not be retrieved. Please try again later.";
}


