namespace TaskForge.Domain.Entities;

public class Comment
{
	public Guid Id { get; set; } = Guid.NewGuid();
	public Guid IssueId { get; set; }
	public string Body { get; set; } = null!;
	public string Author { get; set; } = "system";
	public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

