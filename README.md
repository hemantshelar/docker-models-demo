# Docker Models + Semantic Kernel (learning sample)

A minimal **.NET 8** console app that calls **Docker Model Runner**’s **OpenAI-compatible** HTTP API through **Semantic Kernel**, so you can swap models by configuration only.

## Prerequisites

1. **Docker Desktop** with **Models** / **Model Runner** enabled.
2. **Host TCP** access to Model Runner (default **port 12434**). See [Enable Docker Model Runner](https://docs.docker.com/ai/model-runner/api-reference/get-started/#enable-docker-model-runner-in-docker-desktop).
3. At least one model pulled in Docker Desktop (e.g. under **Models → Local**).

## Configuration

Edit [`src/DockerModelsDemo/appsettings.json`](src/DockerModelsDemo/appsettings.json):

| Setting | Purpose |
|--------|---------|
| `Chat:Endpoint` | OpenAI-compatible base URL for clients: `http://localhost:12434/engines/v1` |
| `Chat:ModelId` | Full model id passed to the API (required) |
| `Chat:MaxTokens` | Generation limit |
| `Chat:Temperature` | Sampling temperature |

### Example model ids (change only `ModelId` to switch models)

- `ai/qwen3:0.6B-Q4_K_M` — small / fast for experiments  
- `ai/gemma3-qat:4B-Q4_K_M`  
- `ai/deepseek-r1-distill-llama:latest`  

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
| `Chat/ChatOptions.cs` | Options bound from configuration |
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
