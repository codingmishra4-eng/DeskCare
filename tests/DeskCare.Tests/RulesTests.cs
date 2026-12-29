using DeskCare.Models;
using DeskCare.Services;
using Xunit;

namespace DeskCare.Tests;

public class RulesTests
{
    [Theory]
    [InlineData("443", true)]
    [InlineData("0", false)]
    [InlineData("65536", false)]
    [InlineData("abc", false)]
    public void Port_is_validated(string text, bool expected) =>
        Assert.Equal(expected, InputRules.TryParsePort(text, out _));

    [Theory]
    [InlineData(" Example.COM ", "example.com")]
    [InlineData("user@example.com", "example.com")]
    [InlineData("not a domain", null)]
    public void Domain_is_cleaned(string input, string? expected) =>
        Assert.Equal(expected, EmailRecordRules.CleanDomain(input));

    [Fact]
    public void Two_spf_records_are_a_problem() =>
        Assert.Equal("Problem",
            EmailRecordRules.CheckSpf(new[] { "v=spf1 -all", "v=spf1 ~all" }).Status);

    [Fact]
    public void Missing_spf_is_reported() =>
        Assert.Equal("Missing", EmailRecordRules.CheckSpf(new[] { "other text" }).Status);

    [Theory]
    [InlineData("v=DMARC1; p=none", "Warning")]
    [InlineData("v=DMARC1; p=reject", "Found")]
    public void Dmarc_policy_is_checked(string record, string expected) =>
        Assert.Equal(expected, EmailRecordRules.CheckDmarc(new[] { record }).Status);

    [Fact]
    public void Report_includes_issue_and_fix()
    {
        var issue = new Issue { Id = 1, Title = "Printer offline", Fix = "Restarted spooler" };

        var report = ReportBuilder.Build(DateTime.Now, "Windows", "8 GB",
            Array.Empty<DriveRow>(), new[] { issue }, Array.Empty<EventRow>());

        Assert.Contains("Printer offline", report);
        Assert.Contains("Restarted spooler", report);
    }
}
