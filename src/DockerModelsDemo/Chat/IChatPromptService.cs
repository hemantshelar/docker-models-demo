namespace DockerModelsDemo.Chat;

public interface IChatPromptService
{
    Task<string> CompleteAsync(string userMessage, CancellationToken cancellationToken = default);
}
