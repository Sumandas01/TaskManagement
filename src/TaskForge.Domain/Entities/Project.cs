namespace TaskForge.Domain.Entities;

public class Project
{
	public Guid Id { get; set; } = Guid.NewGuid();
	public string Key { get; set; } = null!;
	public string Name { get; set; } = null!;
	public string? Description { get; set; }
	public ICollection<Issue> Issues { get; set; } = new List<Issue>();
}

