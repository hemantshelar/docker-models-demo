namespace DockerModelsDemo.Chat.Presets;

/// <summary>ai/qwen2:0.5B-Q4_K_M</summary>
public sealed class Qwen2ChatOptions : IChatOptions
{
    public string DisplayName => "Qwen 2";

    public string Endpoint => ChatOptionDefaults.Endpoint;

    public string ModelId => "ai/qwen2:0.5B-Q4_K_M";

    public int MaxTokens => ChatOptionDefaults.MaxTokens;

    public double Temperature => ChatOptionDefaults.Temperature;
}
