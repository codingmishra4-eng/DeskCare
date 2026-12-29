using System.IO;
using DeskCare.Data;
using DeskCare.Services;
using Microsoft.Win32;

namespace DeskCare.ViewModels;

public class EventsViewModel : ObservableObject
{
    private string _logName = "System";
    private List<EventRow> _events = new();

    public string[] LogNames { get; } = { "System", "Application" };
    public string LogName { get => _logName; set => Set(ref _logName, value); }
    public List<EventRow> Events { get => _events; set => Set(ref _events, value); }

    public RelayCommand LoadCommand { get; }
    public RelayCommand ExportCommand { get; }

    public EventsViewModel()
    {
        LoadCommand = new RelayCommand(LoadAsync);
        ExportCommand = new RelayCommand(Export);
    }

    private async Task LoadAsync()
    {
        var name = LogName;
        Events = await Task.Run(() => EventLogService.GetRecentErrors(name));
    }

    private void Export()
    {
        var dialog = new SaveFileDialog
        {
            FileName = $"DeskCare-report-{DateTime.Now:yyyyMMdd-HHmm}.txt",
            Filter = "Text file|*.txt"
        };
        if (dialog.ShowDialog() != true) return;

        var report = ReportBuilder.Build(DateTime.Now,
            SystemInfoService.GetOs(),
            SystemInfoService.GetMemory(),
            SystemInfoService.GetDrives(),
            new IssueRepository().Search(""),
            Events);
        File.WriteAllText(dialog.FileName, report);
    }
}
