using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace DeskCare.Services;

public static class NetworkService
{
    public static async Task<string> PingAsync(string host)
    {
        try
        {
            using var ping = new Ping();
            var reply = await ping.SendPingAsync(host, 3000);
            return reply.Status == IPStatus.Success
                ? $"Ping OK: {reply.Address} replied in {reply.RoundtripTime} ms"
                : $"Ping failed: {reply.Status} (some servers block ping)";
        }
        catch (PingException ex)
        {
            return $"Ping error: {ex.GetBaseException().Message}";
        }
    }

    public static async Task<string> LookupAsync(string host)
    {
        try
        {
            var addresses = await Dns.GetHostAddressesAsync(host);
            return $"DNS OK: {string.Join(", ", addresses.Select(a => a.ToString()))}";
        }
        catch (Exception ex) when (ex is SocketException or ArgumentException)
        {
            return $"DNS lookup failed: {ex.Message}";
        }
    }

    public static async Task<string> TestPortAsync(string host, int port)
    {
        using var client = new TcpClient();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(3));
        try
        {
            await client.ConnectAsync(host, port, timeout.Token);
            return $"Port {port} is open on {host}";
        }
        catch (OperationCanceledException)
        {
            return $"Port {port}: no response within 3 seconds";
        }
        catch (SocketException ex)
        {
            return $"Port {port}: {ex.Message}";
        }
    }
}
