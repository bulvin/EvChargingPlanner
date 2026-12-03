using EvChargingPlanner.Api.Services.CarbonIntensity;

namespace EvChargingPlanner.Api.Features.FindBestChargingWindow;

public record BestChargingWindowResult(DateTimeOffset From, DateTimeOffset To, decimal AverageCleanEnergyShare);

public class FindBestChargingWindow(CarbonIntensityService service, TimeProvider timeProvider)
{
    private static readonly HashSet<string> CleanFuels = ["biomass", "nuclear", "hydro", "wind", "solar"];

    public async Task<BestChargingWindowResult> Handle(int chargingHours, CancellationToken ct = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(chargingHours, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(chargingHours, 6);

        var todayUtc = new DateTimeOffset(timeProvider.GetUtcNow().UtcDateTime.Date, TimeSpan.Zero);

        var from = todayUtc.AddDays(1);
        var to   = from.AddDays(2);
        var intervalsNeeded = chargingHours * 2;

        var forecastIntervals = await service.GetGeneration(from, to, ct);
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
            throw new InvalidOperationException(
                "The forecast does not contain a complete charging window.");

        var bestWindowEndIndex = bestWindowStartIndex + intervalsNeeded - 1;

        return new BestChargingWindowResult(
            forecastIntervals[bestWindowStartIndex].From,
            forecastIntervals[bestWindowEndIndex].To,
            Math.Round(bestWindowCleanEnergySum / intervalsNeeded, 1));
    }
}
