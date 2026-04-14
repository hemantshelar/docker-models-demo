namespace DockerModelsDemo.Chat;

internal sealed class MergedChatOptions : IChatOptions
{
    public MergedChatOptions(string displayName, string endpoint, string modelId, int maxTokens, double temperature)
    {
        DisplayName = displayName;
        Endpoint = endpoint;
        ModelId = modelId;
        MaxTokens = maxTokens;
        Temperature = temperature;
    }

    public string DisplayName { get; }
    public string Endpoint { get; }
    public string ModelId { get; }
    public int MaxTokens { get; }
    public double Temperature { get; }
}
