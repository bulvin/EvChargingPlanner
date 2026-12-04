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
    public async Task<GenerationFetchResult> GetGeneration(DateTimeOffset from, DateTimeOffset to, CancellationToken cancellationToken = default)
    {
        const string format = "yyyy-MM-ddTHH:mmZ";

        using var response = await api.GetGeneration(
            from.ToString(format, CultureInfo.InvariantCulture),
            to.ToString(format, CultureInfo.InvariantCulture),
            cancellationToken);

        if (response.IsSuccessfulWithContent)
        {
            return response.Content;
        }

        var apiException = response.Error as ApiException;
        CarbonIntensityErrorResponse? errorResponse = null;
        if (apiException is not null)
        {
            apiException.TryGetContentAs(out errorResponse);
        }

        logger.LogError(
            response.Error,
            "Carbon Intensity API request failed. Status: {StatusCode}. Code: {ErrorCode}. Message: {ErrorMessage}. Body: {ErrorBody}",
            response.StatusCode,
            errorResponse?.Error?.Code,
            errorResponse?.Error?.Message,
            apiException?.Content);
        
        if (!string.IsNullOrWhiteSpace(errorResponse?.Error?.Code)
            && !string.IsNullOrWhiteSpace(errorResponse.Error.Message))
        {
            return errorResponse with { StatusCode = response.StatusCode };
        }

        return new CarbonIntensityUnavailable();
    }
}
