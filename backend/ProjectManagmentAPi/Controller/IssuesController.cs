using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectManagementAPI.Data;
using ProjectManagementAPI.DTOs;
using ProjectManagementAPI.Models;
using ProjectManagementAPI.Models.Enums;

namespace ProjectManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]   // Route = api/issues
    public class IssuesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public IssuesController(AppDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // GET api/issues
        // Returns all issues across all projects
        // ==========================================
        [HttpGet]
        public async Task<ActionResult<IEnumerable<IssueDto>>> GetIssues()
        {
            var issues = await _context.Issues
                .Include(i => i.Project)
                .Select(i => new IssueDto
                {
                    Id = i.Id,
                    Title = i.Title,
                    Description = i.Description,
                    Status = i.Status.ToString(),
                    Priority = i.Priority.ToString(),
                    ProjectId = i.ProjectId,
                    ProjectName = i.Project != null ? i.Project.Name : string.Empty
                })
                .ToListAsync();

            return Ok(issues);
        }

        // ==========================================
        // GET api/issues/5
        // Returns a single issue by ID
        // ==========================================
        [HttpGet("{id}")]
        public async Task<ActionResult<IssueDto>> GetIssue(int id)
        {
            var issue = await _context.Issues
                .Include(i => i.Project)
                .Where(i => i.Id == id)
                .Select(i => new IssueDto
                {
                    Id = i.Id,
                    Title = i.Title,
                    Description = i.Description,
                    Status = i.Status.ToString(),
                    Priority = i.Priority.ToString(),
                    ProjectId = i.ProjectId,
                    ProjectName = i.Project != null ? i.Project.Name : string.Empty
                })
                .FirstOrDefaultAsync();

            if (issue == null)
                return NotFound(new { message = $"Issue with ID {id} not found." });

            return Ok(issue);
        }

        // ==========================================
        // GET api/projects/{projectId}/issues
        // Returns all issues for a specific project
        // With optional filtering + searching (Phase 3 & 4)
        // ==========================================
        [HttpGet("/api/projects/{projectId}/issues")]
        public async Task<ActionResult<IEnumerable<IssueDto>>> GetIssuesByProject(
            int projectId,
            [FromQuery] IssueStatus? status,
            [FromQuery] Priority? priority,
            [FromQuery] string? search,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            // First check the project exists
            var projectExists = await _context.Projects.AnyAsync(p => p.Id == projectId);
            if (!projectExists)
                return NotFound(new { message = $"Project with ID {projectId} not found." });

            // Build query dynamically based on filters
            var query = _context.Issues
                .Include(i => i.Project)
                .Where(i => i.ProjectId == projectId)
                .AsQueryable();

            // Filter by status if provided
            if (status.HasValue)
                query = query.Where(i => i.Status == status.Value);

            // Filter by priority if provided
            if (priority.HasValue)
                query = query.Where(i => i.Priority == priority.Value);

            // Search by title or description (case-insensitive)
            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchLower = search.ToLower();
                query = query.Where(i =>
                    i.Title.ToLower().Contains(searchLower) ||
                    (i.Description != null && i.Description.ToLower().Contains(searchLower)));
            }

            // Get total count BEFORE pagination (for frontend to know total pages)
            var totalCount = await query.CountAsync();

            // Apply pagination
            var issues = await query
                .Skip((pageNumber - 1) * pageSize)   // Skip pages before this one
                .Take(pageSize)                        // Take only this page's items
                .Select(i => new IssueDto
                {
                    Id = i.Id,
                    Title = i.Title,
                    Description = i.Description,
                    Status = i.Status.ToString(),
                    Priority = i.Priority.ToString(),
                    ProjectId = i.ProjectId,
                    ProjectName = i.Project != null ? i.Project.Name : string.Empty
                })
                .ToListAsync();

            // Return pagination metadata in response headers
            Response.Headers.Append("X-Total-Count", totalCount.ToString());
            Response.Headers.Append("X-Page-Number", pageNumber.ToString());
            Response.Headers.Append("X-Page-Size", pageSize.ToString());
            Response.Headers.Append("X-Total-Pages",
                ((int)Math.Ceiling((double)totalCount / pageSize)).ToString());

            return Ok(issues);
        }

        // ==========================================
        // POST api/issues
        // Creates a new issue
        // ==========================================
        [HttpPost]
        public async Task<ActionResult<IssueDto>> CreateIssue([FromBody] CreateIssueDto dto)
        {
            // Validate the project exists before creating an issue for it
            var project = await _context.Projects.FindAsync(dto.ProjectId);
            if (project == null)
                return BadRequest(new { message = $"Project with ID {dto.ProjectId} does not exist." });

            var issue = new Issue
            {
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                Priority = dto.Priority,
                ProjectId = dto.ProjectId
            };

            _context.Issues.Add(issue);
            await _context.SaveChangesAsync();

            var responseDto = new IssueDto
            {
                Id = issue.Id,
                Title = issue.Title,
                Description = issue.Description,
                Status = issue.Status.ToString(),
                Priority = issue.Priority.ToString(),
                ProjectId = issue.ProjectId,
                ProjectName = project.Name
            };

            return CreatedAtAction(nameof(GetIssue), new { id = issue.Id }, responseDto);
        }

        // ==========================================
        // PUT api/issues/5
        // Fully updates an issue
        // ==========================================
        [HttpPut("{id}")]
        public async Task<ActionResult<IssueDto>> UpdateIssue(int id, [FromBody] UpdateIssueDto dto)
        {
            var issue = await _context.Issues
                .Include(i => i.Project)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (issue == null)
                return NotFound(new { message = $"Issue with ID {id} not found." });

            issue.Title = dto.Title;
            issue.Description = dto.Description;
            issue.Status = dto.Status;
            issue.Priority = dto.Priority;

            await _context.SaveChangesAsync();

            return Ok(new IssueDto
            {
                Id = issue.Id,
                Title = issue.Title,
                Description = issue.Description,
                Status = issue.Status.ToString(),
                Priority = issue.Priority.ToString(),
                ProjectId = issue.ProjectId,
                ProjectName = issue.Project?.Name ?? string.Empty
            });
        }

        // ==========================================
        // PATCH api/issues/5/complete
        // Marks an issue as Completed (status-only update)
        // ==========================================
        [HttpPatch("{id}/complete")]
        public async Task<ActionResult<IssueDto>> CompleteIssue(int id)
        {
            var issue = await _context.Issues
                .Include(i => i.Project)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (issue == null)
                return NotFound(new { message = $"Issue with ID {id} not found." });

            if (issue.Status == IssueStatus.Completed)
                return BadRequest(new { message = "Issue is already marked as Completed." });

            issue.Status = IssueStatus.Completed;
            await _context.SaveChangesAsync();

            return Ok(new IssueDto
            {
                Id = issue.Id,
                Title = issue.Title,
                Description = issue.Description,
                Status = issue.Status.ToString(),
                Priority = issue.Priority.ToString(),
                ProjectId = issue.ProjectId,
                ProjectName = issue.Project?.Name ?? string.Empty
            });
        }

        // ==========================================
        // DELETE api/issues/5
        // Deletes an issue
        // ==========================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteIssue(int id)
        {
            var issue = await _context.Issues.FindAsync(id);

            if (issue == null)
                return NotFound(new { message = $"Issue with ID {id} not found." });

            _context.Issues.Remove(issue);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}