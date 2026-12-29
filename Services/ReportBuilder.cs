using System.Text;
using DeskCare.Models;

namespace DeskCare.Services;

public static class ReportBuilder
{
    public static string Build(DateTime created, string os, string memory,
        IEnumerable<DriveRow> drives, IEnumerable<Issue> issues, IEnumerable<EventRow> events)
    {
        var report = new StringBuilder();
        report.AppendLine("DeskCare Report");
        report.AppendLine($"Created: {created:dd-MM-yyyy HH:mm}");
        report.AppendLine($"OS: {os}");
        report.AppendLine($"RAM: {memory}");

        report.AppendLine().AppendLine("DRIVES");
        foreach (var d in drives)
            report.AppendLine($"{d.Name}  {d.Free} free of {d.Total} ({d.Used} used)");

        report.AppendLine().AppendLine("ISSUES");
        foreach (var i in issues)
            report.AppendLine($"#{i.Id} [{i.Status}] {i.Title} | Fix: {(i.Fix.Length > 0 ? i.Fix : "-")}");

        report.AppendLine().AppendLine("RECENT ERRORS");
        foreach (var e in events)
            report.AppendLine($"{e.Time:dd-MM-yyyy HH:mm} {e.Level} {e.Source} ({e.EventId}): {e.Message}");

        return report.ToString();
    }
}
