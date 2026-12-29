using System.Diagnostics.Eventing.Reader;

namespace DeskCare.Services;

public record EventRow(DateTime? Time, string Level, string Source, int EventId, string Message);

public static class EventLogService
{
    // Level 1 is Critical and level 2 is Error.
    public static List<EventRow> GetRecentErrors(string logName, int count = 50)
    {
        var query = new EventLogQuery(logName, PathType.LogName, "*[System[(Level=1 or Level=2)]]")
        {
            ReverseDirection = true // newest first
        };
        var rows = new List<EventRow>();
        using var reader = new EventLogReader(query);
        while (rows.Count < count)
        {
            using var record = reader.ReadEvent();
            if (record is null) break;
            rows.Add(new EventRow(record.TimeCreated,
                record.Level == 1 ? "Critical" : "Error",
                record.ProviderName ?? "Unknown",
                record.Id,
                Describe(record)));
        }
        return rows;
    }

    private static string Describe(EventRecord record)
    {
        try
        {
            var text = record.FormatDescription();
            return string.IsNullOrWhiteSpace(text)
                ? "(no description)"
                : text.ReplaceLineEndings(" ");
        }
        catch (EventLogException)
        {
            return "(description unavailable)";
        }
    }
}
