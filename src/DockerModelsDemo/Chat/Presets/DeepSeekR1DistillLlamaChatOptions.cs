namespace DockerModelsDemo.Chat.Presets;

/// <summary>ai/deepseek-r1-distill-llama:latest</summary>
public sealed class DeepSeekR1DistillLlamaChatOptions : IChatOptions
{
    public string DisplayName => "DeepSeek R1 Distill Llama";

    public string Endpoint => ChatOptionDefaults.Endpoint;

    public string ModelId => "ai/deepseek-r1-distill-llama:latest";

    public int MaxTokens => ChatOptionDefaults.MaxTokens;

    public double Temperature => ChatOptionDefaults.Temperature;
}
