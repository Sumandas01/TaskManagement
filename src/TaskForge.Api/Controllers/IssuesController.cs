using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskForge.Domain.Entities;
using TaskForge.Infrastructure;

namespace TaskForge.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IssuesController : ControllerBase
{
	private readonly AppDbContext _db;
	public IssuesController(AppDbContext db) => _db = db;

	[HttpGet]
	public async Task<ActionResult<IEnumerable<Issue>>> Get([FromQuery] Guid? projectId)
	{
		IQueryable<Issue> q = _db.Issues.AsNoTracking();
		if (projectId.HasValue) q = q.Where(i => i.ProjectId == projectId);
		return Ok(await q.OrderByDescending(i => i.CreatedAt).ToListAsync());
	}

	[HttpGet("{id:guid}")]
	public async Task<ActionResult<Issue>> GetById(Guid id)
	{
		var issue = await _db.Issues.Include(i => i.Comments).FirstOrDefaultAsync(i => i.Id == id);
		return issue is null ? NotFound() : Ok(issue);
	}

	[HttpPost]
	public async Task<ActionResult<Issue>> Create(Issue issue)
	{
		issue.Id = Guid.NewGuid();
		issue.CreatedAt = DateTimeOffset.UtcNow;
		_db.Issues.Add(issue);
		await _db.SaveChangesAsync();
		return CreatedAtAction(nameof(GetById), new { id = issue.Id }, issue);
	}

	[HttpPut("{id:guid}")]
	public async Task<IActionResult> Update(Guid id, Issue update)
	{
		var existing = await _db.Issues.FindAsync(id);
		if (existing is null) return NotFound();
		existing.Title = update.Title;
		existing.Description = update.Description;
		existing.Status = update.Status;
		existing.Priority = update.Priority;
		existing.Type = update.Type;
		existing.Assignee = update.Assignee;
		existing.UpdatedAt = DateTimeOffset.UtcNow;
		await _db.SaveChangesAsync();
		return NoContent();
	}

	[HttpDelete("{id:guid}")]
	public async Task<IActionResult> Delete(Guid id)
	{
		var existing = await _db.Issues.FindAsync(id);
		if (existing is null) return NotFound();
		_db.Remove(existing);
		await _db.SaveChangesAsync();
		return NoContent();
	}
}

