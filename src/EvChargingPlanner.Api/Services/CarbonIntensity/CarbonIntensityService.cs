using System.Globalization;
using Refit;

namespace EvChargingPlanner.Api.Services.CarbonIntensity;

public interface ICarbonIntensityApi
{
    [Get("/generation/{from}/{to}")]
    [QueryUriFormat(UriFormat.Unescaped)]
    Task<ApiResponse<GenerationResponse>> GetGeneration(string from, string to, CancellationToken cancellationToken = default);
}

public sealed class CarbonIntensityService(ICarbonIntensityApi api, ILogger<CarbonIntensityService> logger)
{
    public async Task<IReadOnlyList<Generation>> GetGeneration(DateTimeOffset from, DateTimeOffset to, CancellationToken cancellationToken = default)
    {
        const string format = "yyyy-MM-ddTHH:mmZ";

        using var response = await api.GetGeneration(
            from.ToString(format, CultureInfo.InvariantCulture),
            to.ToString(format, CultureInfo.InvariantCulture),
            cancellationToken);

        if (response.IsSuccessfulWithContent)
        {
            return response.Content.Generations;
        }

        var errorBody = (response.Error as ApiException)?.Content;

        logger.LogError(
            response.Error,
            "Carbon Intensity API request failed. Status: {StatusCode}. Body: {ErrorBody}",
            response.StatusCode,
            errorBody);

        return [];
    }
}
