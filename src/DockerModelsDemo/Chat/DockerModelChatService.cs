using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace DockerModelsDemo.Chat;

public sealed class DockerModelChatService : IChatPromptService
{
    private readonly Kernel _kernel;
    private readonly ChatOptions _options;
    private readonly ILogger<DockerModelChatService> _logger;

    public DockerModelChatService(
        Kernel kernel,
        IOptions<ChatOptions> options,
        ILogger<DockerModelChatService> logger)
    {
        _kernel = kernel;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<string> CompleteAsync(string userMessage, CancellationToken cancellationToken = default)
    {
        var chat = _kernel.GetRequiredService<IChatCompletionService>();

        var history = new ChatHistory();
        history.AddSystemMessage("You are a helpful assistant.");
        history.AddUserMessage(userMessage);

        var settings = new OpenAIPromptExecutionSettings
        {
            MaxTokens = _options.MaxTokens,
            Temperature = (float)_options.Temperature,
        };

        _logger.LogInformation("Sending chat completion (model {ModelId})", _options.ModelId);

        var result = await chat.GetChatMessageContentAsync(history, settings, _kernel, cancellationToken).ConfigureAwait(false);

        var text = result.Content ?? string.Empty;
        _logger.LogInformation("Received completion ({Length} chars)", text.Length);
        return text;
    }
}
