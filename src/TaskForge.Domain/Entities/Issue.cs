namespace TaskForge.Domain.Entities;

public enum IssueStatus { Backlog, ToDo, InProgress, Done }
public enum IssuePriority { Low, Medium, High, Critical }
public enum IssueType { Task, Bug, Story, Epic }

public class Issue
{
	public Guid Id { get; set; } = Guid.NewGuid();
	public Guid ProjectId { get; set; }
	public string Title { get; set; } = null!;
	public string? Description { get; set; }
	public IssueStatus Status { get; set; } = IssueStatus.Backlog;
	public IssuePriority Priority { get; set; } = IssuePriority.Medium;
	public IssueType Type { get; set; } = IssueType.Task;
	public string? Assignee { get; set; }
	public string Reporter { get; set; } = "system";
	public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	public DateTimeOffset? UpdatedAt { get; set; }
	public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}

