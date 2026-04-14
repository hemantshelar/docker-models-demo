namespace DockerModelsDemo.Chat.Presets;

/// <summary>ai/gemma3-qat:4B-Q4_K_M (Docker Models local).</summary>
public sealed class Gemma3QatChatOptions : IChatOptions
{
    public string DisplayName => "Gemma 3 QAT";

    public string Endpoint => ChatOptionDefaults.Endpoint;

    public string ModelId => "ai/gemma3-qat:4B-Q4_K_M";

    public int MaxTokens => ChatOptionDefaults.MaxTokens;

    public double Temperature => ChatOptionDefaults.Temperature;
}
