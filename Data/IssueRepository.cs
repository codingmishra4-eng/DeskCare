using DeskCare.Models;
using Microsoft.EntityFrameworkCore;

namespace DeskCare.Data;

// All database work lives here, so the screens never touch SQL directly.
public class IssueRepository
{
    public IssueRepository()
    {
        using var db = new AppDbContext();
        db.Database.EnsureCreated();
    }

    public List<Issue> Search(string term)
    {
        using var db = new AppDbContext();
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
        using var db = new AppDbContext();
        db.Issues.Add(issue);
        db.SaveChanges();
    }

    public void Update(int id, IssueStatus status, string fix)
    {
        using var db = new AppDbContext();
        var issue = db.Issues.Find(id)
            ?? throw new InvalidOperationException("Issue not found.");
        issue.Status = status;
        issue.Fix = fix.Trim();
        db.SaveChanges();
    }
}
