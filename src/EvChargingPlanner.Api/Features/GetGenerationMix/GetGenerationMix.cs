using EvChargingPlanner.Api.Services.CarbonIntensity;

namespace EvChargingPlanner.Api.Features.GetGenerationMix;

public class GetGenerationMix(CarbonIntensityService service, TimeProvider timeProvider)
{
    private static readonly HashSet<string> CleanFuels = ["biomass", "nuclear", "hydro", "wind", "solar"];
    private const int RangeOfDays= 3;

    public async Task<GetGenerationMixResult> Handle(CancellationToken ct = default)
    {
        var from = new DateTimeOffset(timeProvider.GetUtcNow().UtcDateTime.Date, TimeSpan.Zero);
        var to = from.AddDays(RangeOfDays);
        
        var generation = await service.GetGeneration(from, to, ct);
        if (generation is CarbonIntensityErrorResponse errorResponse)
            return errorResponse;

        if (generation is not GenerationResponse forecast)
            return new CarbonIntensityUnavailable();

        var intervals = forecast.Generations;

        Dictionary<DateOnly, int> intervalCountPerDay = new();
        Dictionary<DateOnly, Dictionary<string, decimal>> sumsPerDayAndFuel = new();

        HashSet<DateTimeOffset> receivedSlots = new();

        foreach (var interval in intervals)
        {
            if (IsInvalidInterval(interval, from, to, receivedSlots)) continue;

            var date = DateOnly.FromDateTime(interval.From.UtcDateTime);
            intervalCountPerDay[date] = intervalCountPerDay.GetValueOrDefault(date) + 1;

            if (!sumsPerDayAndFuel.TryGetValue(date, out var fuelSums))
            {
                fuelSums = new Dictionary<string, decimal>();
                sumsPerDayAndFuel[date] = fuelSums;
            }

            foreach (var source in interval.GenerationMix)
            {
                fuelSums[source.Fuel] = fuelSums.GetValueOrDefault(source.Fuel) + source.Perc;
            }
        }

        List<DailyGenerationMix> days = [];

        for (var day = 0; day < RangeOfDays; day++)
        {
            var date = DateOnly.FromDateTime(from.AddDays(day).UtcDateTime);
            Dictionary<string, decimal> averages = new();

            if (!sumsPerDayAndFuel.TryGetValue(date, out var fuelSums))
            {
                days.Add(new DailyGenerationMix(date, averages, null));
                continue;
            }

            var intervalCount = intervalCountPerDay[date];
            var cleanEnergyShare = 0m;

            foreach (var (fuel, sum) in fuelSums)
            {
                var average = sum / intervalCount;
                averages[fuel] = Math.Round(average, 1);

                if (CleanFuels.Contains(fuel))
                    cleanEnergyShare += average;
            }

            days.Add(new DailyGenerationMix(date, averages, Math.Round(cleanEnergyShare, 1)) { ReceivedSlots = intervalCount });
        }

        return new GetGenerationMixResponse(days);
    }

    private static bool IsInvalidInterval(Generation interval, DateTimeOffset from, DateTimeOffset to,
        HashSet<DateTimeOffset> receivedSlots)
    {
        if (interval.From < from || interval.From >= to
                                 || interval.To - interval.From != TimeSpan.FromMinutes(30)
                                 || interval.GenerationMix.Count == 0
                                 || !receivedSlots.Add(interval.From))
            return true;
        return false;
    }
}

