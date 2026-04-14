using System.Linq;
using DockerModelsDemo.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using ModelContextProtocol.Client;

namespace DockerModelsDemo.Hosting;

/// <summary>Connects to a stdio MCP server at startup and registers tools on the shared kernel.</summary>
public sealed class McpToolRegistrationHostedService : IHostedService, IAsyncDisposable
{
    private readonly McpStdioOptions _options;
    private readonly Kernel _kernel;
    private readonly ILogger<McpToolRegistrationHostedService> _logger;
    private McpClient? _client;

    public McpToolRegistrationHostedService(
        IOptions<McpStdioOptions> mcpOptions,
        Kernel kernel,
        ILogger<McpToolRegistrationHostedService> logger)
    {
        _options = mcpOptions.Value;
        _kernel = kernel;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!_options.Enabled)
        {
            _logger.LogInformation("MCP client is disabled (Mcp:Enabled=false).");
            return;
        }

        try
        {
            _client = await McpClient
                .CreateAsync(
                    new StdioClientTransport(new()
                    {
                        Name = _options.PluginName,
                        Command = _options.Command,
                        Arguments = _options.Arguments,
                    }),
                    cancellationToken: cancellationToken)
                .ConfigureAwait(false);

            var tools = await _client.ListToolsAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
            var list = tools.ToList();
            _kernel.Plugins.AddFromFunctions(_options.PluginName, list.Select(t => t.AsKernelFunction()));
            _logger.LogInformation("Registered {Count} MCP tools under plugin {PluginName}.", list.Count, _options.PluginName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MCP connection failed; continuing without MCP tools.");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public async ValueTask DisposeAsync()
    {
        if (_client is not null)
            await _client.DisposeAsync().ConfigureAwait(false);
    }
}
