namespace DockerModelsDemo.Chat;

/// <summary>Selects which local Docker model preset to use. Bound from Chat:Preset.</summary>
public enum ChatPreset
{
    DeepSeekR1 = 0,
    Qwen2 = 1,
    Gemma2It = 2,
}
