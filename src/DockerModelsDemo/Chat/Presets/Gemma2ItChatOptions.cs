namespace DockerModelsDemo.Chat.Presets;

/// <summary>ai/gemma2-9b-it:Q4_K_M</summary>
public sealed class Gemma2ItChatOptions : IChatOptions
{
    public string DisplayName => "Gemma 2 IT";

    public string Endpoint => ChatOptionDefaults.Endpoint;

    public string ModelId => "ai/gemma2-9b-it:Q4_K_M";

    public int MaxTokens => ChatOptionDefaults.MaxTokens;

    public double Temperature => ChatOptionDefaults.Temperature;
}
