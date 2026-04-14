namespace DockerModelsDemo.Configuration;

/// <summary>Optional stdio MCP server connection; tools are mapped onto the shared <see cref="Microsoft.SemanticKernel.Kernel"/>.</summary>
public sealed class McpStdioOptions
{
    public const string SectionName = "Mcp";

    /// <summary>When true, starts an MCP stdio client on startup and registers tools with Semantic Kernel.</summary>
    public bool Enabled { get; set; }

    /// <summary>Semantic Kernel plugin name for MCP tools.</summary>
    public string PluginName { get; set; } = "McpTools";

    /// <summary>Executable to launch the MCP server (e.g. <c>npx</c> on a machine with Node.js).</summary>
    public string Command { get; set; } = "npx";

    /// <summary>Arguments passed to <see cref="Command"/> (e.g. <c>-y</c>, package name).</summary>
    public string[] Arguments { get; set; } = ["-y", "@modelcontextprotocol/server-everything"];
}
