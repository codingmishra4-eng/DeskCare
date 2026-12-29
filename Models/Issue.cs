namespace DeskCare.Models;

public enum IssueStatus
{
    Open,
    InProgress,
    Resolved
}

public class Issue
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Fix { get; set; } = "";
    public IssueStatus Status { get; set; } = IssueStatus.Open;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
