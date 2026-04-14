namespace DockerModelsDemo.Infrastructure;

/// <summary>Thrown when chat completion cannot reach Docker Model Runner (e.g. port 12434 not listening).</summary>
public sealed class DockerModelRunnerUnavailableException : Exception
{
    public DockerModelRunnerUnavailableException(string endpoint, Exception innerException)
        : base(BuildMessage(endpoint), innerException)
    {
        Endpoint = endpoint;
    }

    public string Endpoint { get; }

    private static string BuildMessage(string endpoint)
    {
        var baseUrl = endpoint.TrimEnd('/');
        return
            $"Cannot reach Docker Model Runner at '{endpoint}'. " +
            $"In Docker Desktop, enable Models / Model Runner and TCP access on port 12434, then verify GET {baseUrl}/models. " +
            "You can override the URL with Chat:Endpoint.";
    }
}
