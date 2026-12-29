using System.IO;
using DeskCare.Data;
using DeskCare.Models;
using Microsoft.Data.Sqlite;
using Xunit;

namespace DeskCare.Tests;

public class IssueRepositoryTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.db");

    [Fact]
    public void Issue_can_be_added_found_and_resolved()
    {
        var repository = new IssueRepository(_path);
        repository.Add(new Issue { Title = "Outlook not syncing" });

        var saved = Assert.Single(repository.Search("outlook"));
        repository.Update(saved.Id, IssueStatus.Resolved, " Repaired profile ");

        var updated = Assert.Single(repository.Search(""));
        Assert.Equal(IssueStatus.Resolved, updated.Status);
        Assert.Equal("Repaired profile", updated.Fix);
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        File.Delete(_path);
    }
}
