using DockerModelsDemo.Chat;
using DockerModelsDemo.Infrastructure;
using DockerModelsDemo.Voice;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddDockerModelsCore(builder.Configuration);

using var host = builder.Build();

var logger = host.Services.GetRequiredService<ILoggerFactory>().CreateLogger("DockerModelsDemo");
var chatOptions = host.Services.GetRequiredService<IChatOptions>();
var chatSelection = host.Services.GetRequiredService<IOptions<ChatSelectionOptions>>().Value;
var http = host.Services.GetRequiredService<IHttpClientFactory>().CreateClient();

if (!chatSelection.SkipStartupConnectivityCheck)
    await DmrConnectivityChecker.TryCheckAsync(http, chatOptions.Endpoint, logger, CancellationToken.None).ConfigureAwait(false);

var chat = host.Services.GetRequiredService<IChatPromptService>();

Console.WriteLine("Docker Models + Semantic Kernel — type a prompt, or 'voice' (Windows), 'exit' to quit.");
Console.WriteLine($"Preset: {chatOptions.DisplayName} — model: {chatOptions.ModelId}");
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
    catch (DockerModelRunnerUnavailableException ex)
    {
        logger.LogWarning("{Message}", ex.Message);
        Console.WriteLine();
        Console.WriteLine(ex.Message);
        Console.WriteLine();
    }
    catch (DockerModelNotFoundException ex)
    {
        logger.LogWarning("{Message}", ex.Message);
        Console.WriteLine();
        Console.WriteLine(ex.Message);
        Console.WriteLine();
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Chat completion failed.");
        Console.WriteLine("Request failed. See logs for details.");
        Console.WriteLine();
    }
}

return 0;
