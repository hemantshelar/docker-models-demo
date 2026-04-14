using DockerModelsDemo.Chat.Presets;

namespace DockerModelsDemo.Chat;

internal static class ChatOptionsFactory
{
    public static IChatOptions CreatePreset(ChatPreset preset) =>
        preset switch
        {
            ChatPreset.DeepSeekR1 => new DeepSeekR1DistillLlamaChatOptions(),
            ChatPreset.Qwen2 => new Qwen2ChatOptions(),
            ChatPreset.Gemma2It => new Gemma2ItChatOptions(),
            ChatPreset.Qwen3 => new Qwen3ChatOptions(),
            ChatPreset.Gemma3Qat => new Gemma3QatChatOptions(),
            _ => throw new ArgumentOutOfRangeException(nameof(preset), preset, "Unknown Chat:Preset."),
        };

    /// <summary>Applies optional Endpoint / MaxTokens / Temperature from configuration onto a preset.</summary>
    public static IChatOptions Merge(IChatOptions preset, ChatSelectionOptions selection)
    {
        var endpoint = string.IsNullOrWhiteSpace(selection.Endpoint) ? preset.Endpoint : selection.Endpoint.Trim();
        var maxTokens = selection.MaxTokens ?? preset.MaxTokens;
        var temperature = selection.Temperature ?? preset.Temperature;
        return new MergedChatOptions(preset.DisplayName, endpoint, preset.ModelId, maxTokens, temperature);
    }
}
