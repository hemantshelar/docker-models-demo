#if WINDOWS_SPEECH
#pragma warning disable CA1416 // System.Speech is Windows-only; this block is compiled only on Windows.
using System.Speech.Recognition;
#endif

namespace DockerModelsDemo.Voice;

/// <summary>Windows-only dictation using System.Speech (learning sample; use Azure Speech or Whisper for production).</summary>
public static class WindowsSpeechToText
{
    /// <summary>Whether this build includes Windows speech recognition.</summary>
    public static bool IsSupported =>
#if WINDOWS_SPEECH
        OperatingSystem.IsWindows();
#else
        false;
#endif

    /// <summary>Blocks until one utterance is recognized (speak, then pause).</summary>
    public static Task<string?> DictateOnceAsync(CancellationToken cancellationToken = default)
    {
#if WINDOWS_SPEECH
        if (!OperatingSystem.IsWindows())
            return Task.FromResult<string?>(null);

        return Task.Run<string?>(() =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            using var engine = new SpeechRecognitionEngine();
            engine.SetInputToDefaultAudioDevice();
            engine.LoadGrammar(new DictationGrammar());
            var result = engine.Recognize();
            cancellationToken.ThrowIfCancellationRequested();
            return result.Text;
        }, cancellationToken);
#else
        _ = cancellationToken;
        return Task.FromResult<string?>(null);
#endif
    }
}

#if WINDOWS_SPEECH
#pragma warning restore CA1416
#endif
