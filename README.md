# Docker Models + Semantic Kernel (learning sample)

A **.NET 8** solution that calls **Docker Model Runner**’s **OpenAI-compatible** HTTP API through **Semantic Kernel**. You pick a **preset** that maps to a known local model id, and you can optionally override endpoint and generation settings. The same core logic is shared by:

- **Console** — interactive REPL (with optional Windows dictation).
- **API** — ASP.NET Core host for containers and HTTP clients, with optional **Model Context Protocol (MCP)** tools mapped onto the kernel for LLM function calling.

## Prerequisites

1. **Docker Desktop** with **Models** / **Model Runner** enabled (for local models).
2. **Host TCP** access to Model Runner (default **port 12434**). See [Enable Docker Model Runner](https://docs.docker.com/ai/model-runner/api-reference/get-started/#enable-docker-model-runner-in-docker-desktop).
3. At least one model pulled in Docker Desktop that matches the preset you select (under **Models → Local**).

## Configuration

Edit [`src/DockerModelsDemo.Console/appsettings.json`](src/DockerModelsDemo.Console/appsettings.json) or [`src/DockerModelsDemo.Api/appsettings.json`](src/DockerModelsDemo.Api/appsettings.json):

| Setting | Purpose |
|--------|---------|
| `Chat:Preset` | Which built-in model to use: `DeepSeekR1`, `Qwen2`, `Qwen3`, `Gemma2It`, `Gemma3Qat` (must match a model under Docker **Models → Local**) |
| `Chat:Endpoint` | Optional. Overrides the default DMR OpenAI base URL (`http://localhost:12434/engines/v1`) |
| `Chat:MaxTokens` | Optional. Overrides default generation limit |
| `Chat:Temperature` | Optional. Overrides default sampling temperature |
| `Chat:SkipStartupConnectivityCheck` | When `true`, skips the startup GET `/models` check (no warning if DMR is offline) |
| `Mcp:Enabled` | When `true`, connects to a **stdio** MCP server and registers its tools on the Semantic Kernel (requires the MCP command on the machine, e.g. Node.js `npx`) |
| `Mcp:PluginName` | Semantic Kernel plugin name for MCP tools |
| `Mcp:Command` / `Mcp:Arguments` | Process and arguments to launch the MCP server (default uses `@modelcontextprotocol/server-everything`) |

### Presets and model ids

| Preset | Model id |
|--------|----------|
| `DeepSeekR1` | `ai/deepseek-r1-distill-llama:latest` |
| `Qwen2` | `ai/qwen2:0.5B-Q4_K_M` |
| `Qwen3` | `ai/qwen3:0.6B-Q4_K_M` |
| `Gemma2It` | `ai/gemma2-9b-it:Q4_K_M` |
| `Gemma3Qat` | `ai/gemma3-qat:4B-Q4_K_M` |

Default preset is **`Qwen3`** so it matches common Docker Desktop **Models → Local** listings. If you see **HTTP 404** from the runner, the model name does not match anything installed—pick a preset (or `Chat` overrides) that matches an exact name from that list.

Preset implementations live under [`src/DockerModelsDemo.Core/Chat/Presets/`](src/DockerModelsDemo.Core/Chat/Presets/) and implement [`IChatOptions`](src/DockerModelsDemo.Core/Chat/IChatOptions.cs).

Docker Model Runner ignores API keys; the sample sends a placeholder key because the Semantic Kernel connector expects one.

## Run — console (REPL)

```bash
cd src/DockerModelsDemo.Console
dotnet run
```

- Type a **text prompt** and press Enter.
- Type **`voice`** (Windows builds only) to dictate one utterance with the default microphone; the transcript is sent to the model like any other prompt.
- Type **`exit`** to quit.

## Run — HTTP API

```bash
cd src/DockerModelsDemo.Api
dotnet run
```

- Health: `GET http://localhost:5080/health`
- Chat (JSON): `POST http://localhost:5080/v1/chat` with body `{ "message": "Your question" }`

On startup, the API **GET**s `{Endpoint}/models` to verify Model Runner is reachable (unless `Chat:SkipStartupConnectivityCheck` is `true`).

If you see **connection refused** on port **12434**, Model Runner is not listening: enable **Models** in Docker Desktop, turn on **TCP** access to the API (see Docker docs), and ensure a model is available under **Models → Local**. Until then, chat requests will fail the same way; you can set `SkipStartupConnectivityCheck` to reduce startup noise while you fix networking.

## Run — Docker (API only)

From the repository root (requires Docker Desktop or another Docker engine):

```bash
docker compose up --build
```

The compose file sets `Chat__Endpoint` to `http://host.docker.internal:12434/engines/v1` so the API container can reach Model Runner on the host. **`Mcp:Enabled` is false** in compose by default: the published API image does not include Node.js/`npx`; enable MCP by extending the image, running MCP as a separate service, or using a host-installed stdio server only for local runs.

## Solution layout

| Path | Role |
|------|------|
| [`DockerModelsDemo.slnx`](DockerModelsDemo.slnx) | .NET solution (open with `dotnet build` / Visual Studio 2022+) |
| [`src/DockerModelsDemo.Core/`](src/DockerModelsDemo.Core/) | Shared chat options, Semantic Kernel + optional MCP client registration, connectivity check |
| [`src/DockerModelsDemo.Console/`](src/DockerModelsDemo.Console/) | Generic host + REPL |
| [`src/DockerModelsDemo.Api/`](src/DockerModelsDemo.Api/) | ASP.NET Core minimal API (`/health`, `/v1/chat`) |
| [`Dockerfile`](Dockerfile) | Multi-stage build for **DockerModelsDemo.Api** |
| [`docker-compose.yml`](docker-compose.yml) | Builds and runs the API with host DMR networking |

## Next steps (expand the sample)

- **Streaming**: stream chat completion tokens to the client.
- **Multi-turn memory**: keep `ChatHistory` across turns instead of one-shot prompts.
- **MCP in production**: run MCP servers as separate compose services or use SSE transports as supported by your stack.
- **Production speech**: use **Azure AI Speech** or a local **Whisper** model instead of `System.Speech`.

## References

- [DMR REST API (OpenAI-compatible)](https://docs.docker.com/ai/model-runner/api-reference/)
- [Semantic Kernel — chat completion](https://learn.microsoft.com/semantic-kernel/concepts/ai-services/chat-completion/)
- [.NET — Get started with MCP](https://learn.microsoft.com/dotnet/ai/get-started-mcp)
