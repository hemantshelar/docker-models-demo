namespace DockerModelsDemo.Chat;

/// <summary>Selects which local Docker model preset to use. Bound from Chat:Preset.</summary>
public enum ChatPreset
{
    DeepSeekR1 = 0,
    Qwen2 = 1,
    Gemma2It = 2,
    /// <summary>Matches typical Docker Models listing, e.g. <c>ai/qwen3:0.6B-Q4_K_M</c>.</summary>
    Qwen3 = 3,
    /// <summary>e.g. <c>ai/gemma3-qat:4B-Q4_K_M</c> from Docker Models.</summary>
    Gemma3Qat = 4,
}
