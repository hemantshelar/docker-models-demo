using Microsoft.Extensions.Logging;

namespace DockerModelsDemo.Infrastructure;

/// <summary>Lightweight check that Docker Model Runner is listening (OpenAI-compatible /models).</summary>
public static class DmrConnectivityChecker
{
    public static async Task TryCheckAsync(
        HttpClient http,
        string enginesV1BaseUrl,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        var baseUrl = enginesV1BaseUrl.TrimEnd('/');
        var url = $"{baseUrl}/models";

        try
        {
            using var response = await http.GetAsync(new Uri(url), cancellationToken).ConfigureAwait(false);
            if (response.IsSuccessStatusCode)
            {
                logger.LogInformation("Docker Model Runner responded OK for GET {Url}", url);
            }
            else
            {
                logger.LogWarning(
                    "Docker Model Runner returned {Status} for GET {Url}. Check Model Runner and TCP on 12434.",
                    (int)response.StatusCode,
                    url);
            }
        }
        catch (Exception ex) when (DmrNetworkErrors.IsLikelyServiceUnreachable(ex))
        {
            logger.LogWarning(
                "Cannot reach Docker Model Runner at {Url}: {Message}. Start Model Runner and enable TCP on port 12434 (Docker Desktop → Settings → Models), or set Chat:SkipStartupConnectivityCheck to true.",
                url,
                ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error while checking Docker Model Runner at {Url}.", url);
        }
    }
}
