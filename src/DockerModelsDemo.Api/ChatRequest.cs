namespace DockerModelsDemo.Api;

public sealed record ChatRequest(string Message);

public sealed record ChatResponse(string Reply);
