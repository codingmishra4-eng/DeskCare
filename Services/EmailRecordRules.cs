namespace DeskCare.Services;

public record EmailCheck(string Record, string Status, string Details);

// Pure rules with no network calls, so they are easy to unit test.
public static class EmailRecordRules
{
    public static string? CleanDomain(string input)
    {
        var domain = input.Trim().ToLowerInvariant();
        domain = domain[(domain.LastIndexOf('@') + 1)..].TrimEnd('.');
        return domain.Contains('.') && Uri.CheckHostName(domain) == UriHostNameType.Dns
            ? domain
            : null;
    }

    public static EmailCheck CheckSpf(IEnumerable<string> txtRecords)
    {
        var spf = txtRecords
            .Where(r => r.Equals("v=spf1", StringComparison.OrdinalIgnoreCase)
                     || r.StartsWith("v=spf1 ", StringComparison.OrdinalIgnoreCase))
            .ToList();

        return spf.Count switch
        {
            0 => new("SPF", "Missing", "No v=spf1 record found"),
            1 => new("SPF", "Found", spf[0]),
            _ => new("SPF", "Problem", "More than one SPF record; there must be only one")
        };
    }

    public static EmailCheck CheckDmarc(IEnumerable<string> txtRecords)
    {
        var dmarc = txtRecords
            .Where(r => r.StartsWith("v=DMARC1", StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (dmarc.Count == 0) return new("DMARC", "Missing", "No v=DMARC1 record found");
        if (dmarc.Count > 1) return new("DMARC", "Problem", "More than one DMARC record");

        var monitorOnly = dmarc[0].Split(';')
            .Any(part => part.Replace(" ", "").Equals("p=none", StringComparison.OrdinalIgnoreCase));
        return new("DMARC", monitorOnly ? "Warning" : "Found", dmarc[0]);
    }

    public static EmailCheck CheckDkim(IEnumerable<string> txtRecords, string selector)
    {
        var key = txtRecords.FirstOrDefault(r => r.Contains("p=", StringComparison.OrdinalIgnoreCase));
        return key is null
            ? new("DKIM", "Not found", $"No key for selector '{selector}'. Check the selector name.")
            : new("DKIM", "Found", key);
    }
}
