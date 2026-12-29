using DnsClient;

namespace DeskCare.Services;

public static class EmailDnsService
{
    private static readonly LookupClient Client = new();

    public static async Task<List<EmailCheck>> CheckAsync(string domain, string selector)
    {
        var mx = (await QueryAsync(domain, QueryType.MX)).Answers.MxRecords()
            .OrderBy(r => r.Preference)
            .Select(r => $"{r.Preference} {r.Exchange.Value}")
            .ToList();

        return new List<EmailCheck>
        {
            mx.Count > 0
                ? new("MX", "Found", string.Join(", ", mx))
                : new("MX", "Missing", "No mail server record found"),
            EmailRecordRules.CheckSpf(await TxtAsync(domain)),
            EmailRecordRules.CheckDkim(await TxtAsync($"{selector}._domainkey.{domain}"), selector),
            EmailRecordRules.CheckDmarc(await TxtAsync($"_dmarc.{domain}"))
        };
    }

    private static async Task<List<string>> TxtAsync(string name) =>
        (await QueryAsync(name, QueryType.TXT)).Answers.TxtRecords()
            .Select(r => string.Concat(r.Text))
            .ToList();

    private static async Task<IDnsQueryResponse> QueryAsync(string name, QueryType type)
    {
        var response = await Client.QueryAsync(name, type);
        // "Name does not exist" means the record is missing. Other errors mean the check failed.
        if (response.HasError && response.Header.ResponseCode != DnsHeaderResponseCode.NotExistentDomain)
            throw new InvalidOperationException($"DNS lookup failed: {response.ErrorMessage}");
        return response;
    }
}
