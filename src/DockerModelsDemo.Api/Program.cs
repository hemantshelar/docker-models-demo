using DockerModelsDemo.Api;
using DockerModelsDemo.Chat;
using DockerModelsDemo.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDockerModelsCore(builder.Configuration);

var app = builder.Build();

await RunStartupConnectivityCheckAsync(app).ConfigureAwait(false);

app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }));

app.MapPost(
    "/v1/chat",
    async ([FromBody] ChatRequest body, IChatPromptService chat, ILoggerFactory loggerFactory, CancellationToken cancellationToken) =>
    {
        if (string.IsNullOrWhiteSpace(body.Message))
            return Results.BadRequest(new { error = "Message is required." });

        var logger = loggerFactory.CreateLogger("Chat");

        try
        {
            var reply = await chat.CompleteAsync(body.Message.Trim(), cancellationToken).ConfigureAwait(false);
            return Results.Ok(new ChatResponse(reply));
        }
        catch (DockerModelRunnerUnavailableException ex)
        {
            logger.LogWarning("{Message}", ex.Message);
            return Results.Json(
                new { error = ex.Message, endpoint = ex.Endpoint },
                statusCode: StatusCodes.Status503ServiceUnavailable);
        }
        catch (DockerModelNotFoundException ex)
        {
            logger.LogWarning("{Message}", ex.Message);
            return Results.Json(
                new { error = ex.Message, modelId = ex.ModelId },
                statusCode: StatusCodes.Status404NotFound);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Chat completion failed.");
            return Results.Problem(detail: ex.Message, statusCode: StatusCodes.Status502BadGateway);
        }
    });

await app.RunAsync();

static async Task RunStartupConnectivityCheckAsync(WebApplication app)
{
    await using var scope = app.Services.CreateAsyncScope();
    var selection = scope.ServiceProvider.GetRequiredService<IOptions<ChatSelectionOptions>>().Value;
    if (selection.SkipStartupConnectivityCheck)
        return;

    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
    var chatOptions = scope.ServiceProvider.GetRequiredService<IChatOptions>();
    var http = scope.ServiceProvider.GetRequiredService<IHttpClientFactory>().CreateClient();
    await DmrConnectivityChecker.TryCheckAsync(http, chatOptions.Endpoint, logger, CancellationToken.None).ConfigureAwait(false);
}
