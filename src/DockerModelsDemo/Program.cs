using DockerModelsDemo.Chat;
using DockerModelsDemo.Infrastructure;
using DockerModelsDemo.Voice;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;

var builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddOptions<ChatOptions>()
    .BindConfiguration(ChatOptions.SectionName)
    .Validate(o => !string.IsNullOrWhiteSpace(o.ModelId), "Chat:ModelId must be set in appsettings.json.");

builder.Services.AddHttpClient();

builder.Services.AddSingleton<Kernel>(sp =>
{
    var opts = sp.GetRequiredService<IOptions<ChatOptions>>().Value;
    var kernelBuilder = Kernel.CreateBuilder();
    kernelBuilder.AddOpenAIChatCompletion(
        modelId: opts.ModelId,
        apiKey: "not-used",
        endpoint: new Uri(opts.Endpoint));
    return kernelBuilder.Build();
});

builder.Services.AddSingleton<IChatPromptService, DockerModelChatService>();

using var host = builder.Build();

var logger = host.Services.GetRequiredService<ILoggerFactory>().CreateLogger("DockerModelsDemo");
var chatOptions = host.Services.GetRequiredService<IOptions<ChatOptions>>().Value;
var http = host.Services.GetRequiredService<IHttpClientFactory>().CreateClient();

await DmrConnectivityChecker.TryCheckAsync(http, chatOptions.Endpoint, logger, CancellationToken.None).ConfigureAwait(false);

var chat = host.Services.GetRequiredService<IChatPromptService>();

Console.WriteLine("Docker Models + Semantic Kernel — type a prompt, or 'voice' (Windows), 'exit' to quit.");
Console.WriteLine($"Using model: {chatOptions.ModelId}");
Console.WriteLine();

while (true)
{
    Console.Write("> ");
    var line = Console.ReadLine();
    if (line is null)
        break;

    var trimmed = line.Trim();
    if (trimmed.Length == 0)
        continue;

    if (trimmed.Equals("exit", StringComparison.OrdinalIgnoreCase))
        break;

    string userMessage;
    if (trimmed.Equals("voice", StringComparison.OrdinalIgnoreCase))
    {
        if (!WindowsSpeechToText.IsSupported)
        {
            Console.WriteLine("Voice input is only available on Windows builds with speech support.");
            continue;
        }

        Console.WriteLine("Listening… speak, then pause.");
        try
        {
            var heard = await WindowsSpeechToText.DictateOnceAsync(CancellationToken.None).ConfigureAwait(false);
            if (string.IsNullOrWhiteSpace(heard))
            {
                Console.WriteLine("(No speech recognized.)");
                continue;
            }

            userMessage = heard.Trim();
            Console.WriteLine($"Heard: {userMessage}");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Speech recognition failed.");
            Console.WriteLine("Speech recognition failed. See logs.");
            continue;
        }
    }
    else
    {
        userMessage = trimmed;
    }

    try
    {
        var reply = await chat.CompleteAsync(userMessage, CancellationToken.None).ConfigureAwait(false);
        Console.WriteLine();
        Console.WriteLine(reply);
        Console.WriteLine();
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Chat completion failed.");
        Console.WriteLine("Request failed. Ensure Docker Model Runner is running and Chat:Endpoint / Chat:ModelId are correct.");
        Console.WriteLine();
    }
}

return 0;
