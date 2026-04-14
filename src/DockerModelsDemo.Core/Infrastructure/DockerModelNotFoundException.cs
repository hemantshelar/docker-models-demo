namespace DockerModelsDemo.Infrastructure;

/// <summary>Thrown when the configured model id returns HTTP 404 from Docker Model Runner.</summary>
public sealed class DockerModelNotFoundException : Exception
{
    public DockerModelNotFoundException(string modelId, Exception innerException)
        : base(BuildMessage(modelId), innerException)
    {
        ModelId = modelId;
    }

    public string ModelId { get; }

    private static string BuildMessage(string modelId) =>
        $"Model '{modelId}' was not found (HTTP 404). In Docker Desktop → Models → Local, pick a model that is downloaded, then set Chat:Preset (or Chat:Endpoint / overrides) so ModelId matches the exact name shown there.";
}
