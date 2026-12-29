using DeskCare.Services;

namespace DeskCare.ViewModels;

public class DashboardViewModel : ObservableObject
{
    private string _os = "";
    private string _memory = "";
    private List<DriveRow> _drives = new();
    private List<ProcessRow> _processes = new();

    public string Os { get => _os; set => Set(ref _os, value); }
    public string Memory { get => _memory; set => Set(ref _memory, value); }
    public List<DriveRow> Drives { get => _drives; set => Set(ref _drives, value); }
    public List<ProcessRow> Processes { get => _processes; set => Set(ref _processes, value); }

    public RelayCommand RefreshCommand { get; }

    public DashboardViewModel()
    {
        RefreshCommand = new RelayCommand(RefreshAsync);
        RefreshCommand.Execute(null);
    }

    private async Task RefreshAsync()
    {
        Os = SystemInfoService.GetOs();
        Memory = SystemInfoService.GetMemory();
        // Task.Run keeps the window responsive while Windows is queried.
        Drives = await Task.Run(SystemInfoService.GetDrives);
        Processes = await Task.Run(() => SystemInfoService.GetTopProcesses());
    }
}
