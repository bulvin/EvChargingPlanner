using System.Text.Json.Serialization;

namespace EvChargingPlanner.Api.Services.CarbonIntensity;

public record GenerationResponse([property: JsonPropertyName("data")] IReadOnlyList<Generation> Generations);

public record Generation(DateTimeOffset From, DateTimeOffset To, IReadOnlyList<GenerationMix> GenerationMix);

public record GenerationMix(string Fuel, decimal Perc);
