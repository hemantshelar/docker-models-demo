namespace DockerModelsDemo.Chat.Presets;

/// <summary>ai/qwen3:0.6B-Q4_K_M (common in Docker Desktop Models → Local).</summary>
public sealed class Qwen3ChatOptions : IChatOptions
{
    public string DisplayName => "Qwen 3";

    public string Endpoint => ChatOptionDefaults.Endpoint;

    public string ModelId => "ai/qwen3:0.6B-Q4_K_M";

    public int MaxTokens => ChatOptionDefaults.MaxTokens;

    public double Temperature => ChatOptionDefaults.Temperature;
}
