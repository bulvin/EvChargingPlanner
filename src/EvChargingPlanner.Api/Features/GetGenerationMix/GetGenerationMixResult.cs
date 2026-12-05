using EvChargingPlanner.Api.Services.CarbonIntensity;

namespace EvChargingPlanner.Api.Features.GetGenerationMix;

public union GetGenerationMixResult(GetGenerationMixResponse, CarbonIntensityErrorResponse, CarbonIntensityUnavailable);

public record GetGenerationMixResponse(List<DailyGenerationMix> Days);

public record DailyGenerationMix(DateOnly Date, Dictionary<string, decimal> Averages, decimal? CleanEnergyShare)
{
    public int ReceivedSlots { get; init; }
    public int ExpectedSlots => 48;
    public string Completeness => ReceivedSlots == 0 ? "missing" : ReceivedSlots == ExpectedSlots ? "complete" : "partial";
}

