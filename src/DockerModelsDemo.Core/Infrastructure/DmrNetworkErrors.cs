using System.Net.Http;
using System.Net.Sockets;

namespace DockerModelsDemo.Infrastructure;

/// <summary>Shared detection for "nothing listening" / transport failures to Docker Model Runner.</summary>
public static class DmrNetworkErrors
{
    /// <summary>True when the exception chain looks like a TCP/HTTP connectivity problem (refused, timeout, etc.).</summary>
    public static bool IsLikelyServiceUnreachable(Exception ex)
    {
        for (var e = ex; e is not null; e = e.InnerException)
        {
            if (e is HttpRequestException or TaskCanceledException)
                return true;
            if (e is SocketException)
                return true;
        }

        return false;
    }
}
