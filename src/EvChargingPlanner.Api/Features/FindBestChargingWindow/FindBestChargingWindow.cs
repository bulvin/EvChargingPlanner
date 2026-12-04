using EvChargingPlanner.Api.Services.CarbonIntensity;

namespace EvChargingPlanner.Api.Features.FindBestChargingWindow;

public class FindBestChargingWindow(CarbonIntensityService service, TimeProvider timeProvider)
{
    private static readonly HashSet<string> CleanFuels = ["biomass", "nuclear", "hydro", "wind", "solar"];

    public async Task<FindBestChargingWindowResult> Handle(int chargingHours, CancellationToken ct = default)
    {
        if (chargingHours is < 1 or > 6)
            return new InvalidChargingDuration(chargingHours);

        var todayUtc = new DateTimeOffset(timeProvider.GetUtcNow().UtcDateTime.Date, TimeSpan.Zero);

        var from = todayUtc.AddDays(1);
        var to   = from.AddDays(2);
        var intervalsNeeded = chargingHours * 2;

        var generation = await service.GetGeneration(from, to, ct);
        if (generation is CarbonIntensityErrorResponse errorResponse)
            return errorResponse;

        if (generation is not GenerationResponse forecast)
            return new CarbonIntensityUnavailable();

        var forecastIntervals = forecast.Generations;
        var cleanEnergySharePerInterval = new decimal[forecastIntervals.Count];

        for (var intervalIndex = 0; intervalIndex < forecastIntervals.Count; intervalIndex++)
        {
            foreach (var fuelGeneration in forecastIntervals[intervalIndex].GenerationMix)
            {
                if (CleanFuels.Contains(fuelGeneration.Fuel))
                    cleanEnergySharePerInterval[intervalIndex] += fuelGeneration.Perc;
            }
        }

        var bestWindowStartIndex = -1;
        var bestWindowCleanEnergySum = 0m;

        for (var candidateWindowStartIndex = 0; candidateWindowStartIndex + intervalsNeeded <= forecastIntervals.Count; candidateWindowStartIndex++)
        {
            var candidateWindowEndIndex = candidateWindowStartIndex + intervalsNeeded - 1;
            var expectedIntervalStart = forecastIntervals[candidateWindowStartIndex].From;
            var candidateWindowCleanEnergySum = 0m;
            var intervalIndex = candidateWindowStartIndex;

            for (; intervalIndex <= candidateWindowEndIndex; intervalIndex++)
            {
                var forecastInterval = forecastIntervals[intervalIndex];

                if (forecastInterval.From != expectedIntervalStart)
                    break;

                candidateWindowCleanEnergySum += cleanEnergySharePerInterval[intervalIndex];
                expectedIntervalStart = forecastInterval.To;
            }
            
            if (intervalIndex <= candidateWindowEndIndex)
                continue;

            if (bestWindowStartIndex == -1 || candidateWindowCleanEnergySum > bestWindowCleanEnergySum)
            {
                bestWindowStartIndex = candidateWindowStartIndex;
                bestWindowCleanEnergySum = candidateWindowCleanEnergySum;
            }
        }

        if (bestWindowStartIndex == -1)
            return new ChargingWindowUnavailable(chargingHours);

        var bestWindowEndIndex = bestWindowStartIndex + intervalsNeeded - 1;

        return new BestChargingWindowResponse(
            forecastIntervals[bestWindowStartIndex].From,
            forecastIntervals[bestWindowEndIndex].To,
            Math.Round(bestWindowCleanEnergySum / intervalsNeeded, 1));
    }
}
