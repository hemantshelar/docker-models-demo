using System.Net;
using DockerModelsDemo.Infrastructure;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace DockerModelsDemo.Chat;

/// <summary>Chat completion via Semantic Kernel with optional automatic MCP tool invocation (function calling).</summary>
public sealed class KernelFunctionCallingChatService : IChatPromptService
{
    private readonly Kernel _kernel;
    private readonly IChatOptions _options;
    private readonly ILogger<KernelFunctionCallingChatService> _logger;

    public KernelFunctionCallingChatService(
        Kernel kernel,
        IChatOptions options,
        ILogger<KernelFunctionCallingChatService> logger)
    {
        _kernel = kernel;
        _options = options;
        _logger = logger;
    }

    public async Task<string> CompleteAsync(string userMessage, CancellationToken cancellationToken = default)
    {
        var settings = new OpenAIPromptExecutionSettings
        {
            MaxTokens = _options.MaxTokens,
            Temperature = (float)_options.Temperature,
            FunctionChoiceBehavior = FunctionChoiceBehavior.Auto(),
        };

        var args = new KernelArguments(settings);
        _logger.LogInformation("Kernel prompt invoke (model {ModelId})", _options.ModelId);

        try
        {
            var result = await _kernel
                .InvokePromptAsync(userMessage, args, cancellationToken: cancellationToken)
                .ConfigureAwait(false);

            var text = result.GetValue<string>() ?? string.Empty;
            _logger.LogInformation("Completed ({Length} chars)", text.Length);
            return text;
        }
        catch (HttpOperationException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            _logger.LogWarning("Model {ModelId} not found (404) at DMR.", _options.ModelId);
            throw new DockerModelNotFoundException(_options.ModelId, ex);
        }
        catch (Exception ex) when (DmrNetworkErrors.IsLikelyServiceUnreachable(ex))
        {
            _logger.LogWarning(
                "Docker Model Runner unreachable at {Endpoint}: {Message}",
                _options.Endpoint,
                ex.Message);
            throw new DockerModelRunnerUnavailableException(_options.Endpoint, ex);
        }
    }
}
