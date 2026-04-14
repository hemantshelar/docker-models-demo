namespace DockerModelsDemo.Chat;

/// <summary>Maps to the "Chat" section in appsettings.json.</summary>
public sealed class ChatOptions
{
    public const string SectionName = "Chat";

    /// <summary>OpenAI-compatible base URL for Docker Model Runner (host TCP).</summary>
    /// <example>http://localhost:12434/engines/v1</example>
    public string Endpoint { get; set; } = "http://localhost:12434/engines/v1";

    /// <summary>Full model id, e.g. ai/qwen3:0.6B-Q4_K_M</summary>
    public string ModelId { get; set; } = "";

    public int MaxTokens { get; set; } = 1024;

    public double Temperature { get; set; } = 0.7;
}
