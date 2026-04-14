namespace DockerModelsDemo.Chat;

/// <summary>Maps to the "Chat" section in appsettings.json. Chooses a preset and optional overrides.</summary>
public sealed class ChatSelectionOptions
{
    public const string SectionName = "Chat";

    /// <summary>Which built-in model preset to use.</summary>
    public ChatPreset Preset { get; set; }

    /// <summary>When set, overrides the preset default DMR OpenAI base URL.</summary>
    public string? Endpoint { get; set; }

    /// <summary>When set, overrides the preset default max tokens.</summary>
    public int? MaxTokens { get; set; }

    /// <summary>When set, overrides the preset default temperature.</summary>
    public double? Temperature { get; set; }

    /// <summary>When true, skips the startup GET /models probe (useful when DMR is intentionally offline).</summary>
    public bool SkipStartupConnectivityCheck { get; set; }
}
