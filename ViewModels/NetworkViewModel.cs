using System.Collections.ObjectModel;
using DeskCare.Services;

namespace DeskCare.ViewModels;

public class NetworkViewModel : ObservableObject
{
    private string _host = "google.com";
    private string _port = "443";

    public string Host { get => _host; set => Set(ref _host, value); }
    public string Port { get => _port; set => Set(ref _port, value); }
    public ObservableCollection<string> Results { get; } = new();

    public RelayCommand PingCommand { get; }
    public RelayCommand LookupCommand { get; }
    public RelayCommand PortCommand { get; }

    public NetworkViewModel()
    {
        PingCommand = new RelayCommand(() => RunAsync(NetworkService.PingAsync));
        LookupCommand = new RelayCommand(() => RunAsync(NetworkService.LookupAsync));
        PortCommand = new RelayCommand(() => RunAsync(TestPortAsync));
    }

    private Task<string> TestPortAsync(string host) =>
        int.TryParse(Port, out var port) && port is > 0 and <= 65535
            ? NetworkService.TestPortAsync(host, port)
            : Task.FromResult("Enter a port from 1 to 65535");

    private async Task RunAsync(Func<string, Task<string>> check)
    {
        var host = Host.Trim();
        var result = host.Length == 0 ? "Enter a host name" : await check(host);
        Results.Insert(0, $"{DateTime.Now:HH:mm:ss}  {host}  -  {result}");
    }
}
