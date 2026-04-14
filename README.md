# Docker Models + Semantic Kernel (learning sample)

A minimal **.NET 8** console app that calls **Docker Model Runner**’s **OpenAI-compatible** HTTP API through **Semantic Kernel**. You pick a **preset** that maps to a known local model id, and you can optionally override endpoint and generation settings.

## Prerequisites

1. **Docker Desktop** with **Models** / **Model Runner** enabled.
2. **Host TCP** access to Model Runner (default **port 12434**). See [Enable Docker Model Runner](https://docs.docker.com/ai/model-runner/api-reference/get-started/#enable-docker-model-runner-in-docker-desktop).
3. At least one model pulled in Docker Desktop that matches the preset you select (under **Models → Local**).

## Configuration

Edit [`src/DockerModelsDemo/appsettings.json`](src/DockerModelsDemo/appsettings.json):

| Setting | Purpose |
|--------|---------|
| `Chat:Preset` | Which built-in model to use: `DeepSeekR1`, `Qwen2`, or `Gemma2It` |
| `Chat:Endpoint` | Optional. Overrides the default DMR OpenAI base URL (`http://localhost:12434/engines/v1`) |
| `Chat:MaxTokens` | Optional. Overrides default generation limit |
| `Chat:Temperature` | Optional. Overrides default sampling temperature |

### Presets and model ids

| Preset | Model id |
|--------|----------|
| `DeepSeekR1` | `ai/deepseek-r1-distill-llama:latest` |
| `Qwen2` | `ai/qwen2:0.5B-Q4_K_M` |
| `Gemma2It` | `ai/gemma2-9b-it:Q4_K_M` |

Implementations live under [`src/DockerModelsDemo/Chat/Presets/`](src/DockerModelsDemo/Chat/Presets/) and implement [`IChatOptions`](src/DockerModelsDemo/Chat/IChatOptions.cs).

Docker Model Runner ignores API keys; the sample sends a placeholder key because the Semantic Kernel connector expects one.

## Run

```bash
cd src/DockerModelsDemo
dotnet run
```

- Type a **text prompt** and press Enter.
- Type **`voice`** (Windows builds only) to dictate one utterance with the default microphone; the transcript is sent to the model like any other prompt.
- Type **`exit`** to quit.

On startup, the app **GET**s `{Endpoint}/models` to verify Model Runner is reachable. If that fails, enable TCP in Docker Desktop and confirm models are listed locally.

## Project layout

| Path | Role |
|------|------|
| `Program.cs` | Generic host, DI, REPL |
| `Chat/IChatOptions.cs` | Resolved endpoint, model id, generation settings |
| `Chat/ChatSelectionOptions.cs` | Bound `Chat` section (preset + optional overrides) |
| `Chat/Presets/*.cs` | Three preset implementations for local Docker models |
| `Chat/DockerModelChatService.cs` | Semantic Kernel chat completion |
| `Infrastructure/DmrConnectivityChecker.cs` | Startup connectivity check |
| `Voice/WindowsSpeechToText.cs` | Optional Windows `System.Speech` dictation (not a substitute for production STT) |

## Next steps (expand the sample)

- **Streaming**: use streaming chat completion APIs and print tokens as they arrive.
- **Semantic Kernel plugins**: add a C# plugin (e.g. current time, file read) and register it on the `Kernel`.
- **Multi-turn memory**: keep `ChatHistory` across turns in the REPL instead of one-shot system + user messages.
- **Production speech**: use **Azure AI Speech** or a local **Whisper** model instead of `System.Speech`.

## References

- [DMR REST API (OpenAI-compatible)](https://docs.docker.com/ai/model-runner/api-reference/)
- [Semantic Kernel — chat completion](https://learn.microsoft.com/semantic-kernel/concepts/ai-services/chat-completion/)
