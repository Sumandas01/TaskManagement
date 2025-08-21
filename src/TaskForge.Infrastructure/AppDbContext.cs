using Microsoft.EntityFrameworkCore;
using TaskForge.Domain.Entities;

namespace TaskForge.Infrastructure;

public class AppDbContext : DbContext
{
	public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

	public DbSet<Project> Projects => Set<Project>();
	public DbSet<Issue> Issues => Set<Issue>();
	public DbSet<Comment> Comments => Set<Comment>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<Project>(b =>
		{
			b.HasKey(p => p.Id);
			b.Property(p => p.Key).HasMaxLength(16).IsRequired();
			b.Property(p => p.Name).HasMaxLength(200).IsRequired();
			b.HasIndex(p => p.Key).IsUnique();
		});

		modelBuilder.Entity<Issue>(b =>
		{
			b.HasKey(i => i.Id);
			b.Property(i => i.Title).HasMaxLength(300).IsRequired();
			b.HasOne<Project>().WithMany(p => p.Issues).HasForeignKey(i => i.ProjectId).OnDelete(DeleteBehavior.Cascade);
			b.HasIndex(i => new { i.ProjectId, i.Status, i.Type, i.Priority });
		});

		modelBuilder.Entity<Comment>(b =>
		{
			b.HasKey(c => c.Id);
			b.Property(c => c.Body).IsRequired();
			b.HasOne<Issue>().WithMany(i => i.Comments).HasForeignKey(c => c.IssueId).OnDelete(DeleteBehavior.Cascade);
		});
	}
}

