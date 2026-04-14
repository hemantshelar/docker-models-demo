namespace DockerModelsDemo.Chat;

/// <summary>Resolved chat settings for Docker Model Runner (OpenAI-compatible) and generation.</summary>
public interface IChatOptions
{
    string DisplayName { get; }
    string Endpoint { get; }
    string ModelId { get; }
    int MaxTokens { get; }
    double Temperature { get; }
}
