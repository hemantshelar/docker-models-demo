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
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Cannot reach Docker Model Runner at {Url}. Enable host TCP (e.g. port 12434) in Docker Desktop Models settings.",
                url);
        }
    }
}
