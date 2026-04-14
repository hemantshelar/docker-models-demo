using DockerModelsDemo.Chat;
using DockerModelsDemo.Configuration;
using DockerModelsDemo.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;

namespace Microsoft.Extensions.DependencyInjection;

public static class DockerModelsServiceCollectionExtensions
{
    public static IServiceCollection AddDockerModelsCore(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddOptions<ChatSelectionOptions>()
            .BindConfiguration(ChatSelectionOptions.SectionName)
            .Validate(
                o => o.Preset is ChatPreset.DeepSeekR1
                    or ChatPreset.Qwen2
                    or ChatPreset.Gemma2It
                    or ChatPreset.Qwen3
                    or ChatPreset.Gemma3Qat,
                "Chat:Preset must be DeepSeekR1, Qwen2, Qwen3, Gemma2It, or Gemma3Qat.");

        services.AddOptions<McpStdioOptions>().BindConfiguration(McpStdioOptions.SectionName);

        services.AddSingleton<IChatOptions>(sp =>
        {
            var selection = sp.GetRequiredService<IOptions<ChatSelectionOptions>>().Value;
            var preset = ChatOptionsFactory.CreatePreset(selection.Preset);
            return ChatOptionsFactory.Merge(preset, selection);
        });

        services.AddHttpClient();

        services.AddSingleton<Kernel>(sp =>
        {
            var opts = sp.GetRequiredService<IChatOptions>();
            var kernelBuilder = Kernel.CreateBuilder();
            kernelBuilder.AddOpenAIChatCompletion(
                modelId: opts.ModelId,
                apiKey: "not-used",
                endpoint: new Uri(opts.Endpoint));
            return kernelBuilder.Build();
        });

        services.AddSingleton<IChatPromptService, KernelFunctionCallingChatService>();
        services.AddHostedService<McpToolRegistrationHostedService>();

        return services;
    }
}
