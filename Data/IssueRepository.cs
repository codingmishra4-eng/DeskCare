using DeskCare.Models;
using Microsoft.EntityFrameworkCore;

namespace DeskCare.Data;

// All database work lives here, so the screens never touch SQL directly.
public class IssueRepository
{
    private readonly string _path;

    // Tests pass their own file, so they never touch your real data.
    public IssueRepository(string? path = null)
    {
        _path = path ?? AppDbContext.DefaultPath();
        using var db = new AppDbContext(_path);
        db.Database.EnsureCreated();
    }

    public List<Issue> Search(string term)
    {
        using var db = new AppDbContext(_path);
        var pattern = $"%{term.Trim()}%";
        return db.Issues
            .Where(i => EF.Functions.Like(i.Title, pattern)
                     || EF.Functions.Like(i.Description, pattern)
                     || EF.Functions.Like(i.Fix, pattern))
            .OrderByDescending(i => i.CreatedAt)
            .ToList();
    }

    public void Add(Issue issue)
    {
        using var db = new AppDbContext(_path);
        db.Issues.Add(issue);
        db.SaveChanges();
    }

    public void Update(int id, IssueStatus status, string fix)
    {
        using var db = new AppDbContext(_path);
        var issue = db.Issues.Find(id)
            ?? throw new InvalidOperationException("Issue not found.");
        issue.Status = status;
        issue.Fix = fix.Trim();
        db.SaveChanges();
    }
}
