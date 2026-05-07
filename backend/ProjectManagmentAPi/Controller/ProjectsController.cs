using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectManagementAPI.Data;
using ProjectManagementAPI.DTOs;
using ProjectManagementAPI.Models;

namespace ProjectManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProjectsController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>Gets all projects with their issue count</summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ProjectDto>>> GetProjects()
        {
            var projects = await _context.Projects
                .Include(p => p.Issues)
                .Select(p => new ProjectDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    StartDate = p.StartDate,
                    TargetEndDate = p.TargetEndDate,
                    IsActive = p.IsActive,
                    IssueCount = p.Issues.Count
                })
                .ToListAsync();

            return Ok(projects);
        }

        /// <summary>Gets a single project by ID</summary>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProjectDto>> GetProject(int id)
        {
            var project = await _context.Projects
                .Include(p => p.Issues)
                .Where(p => p.Id == id)
                .Select(p => new ProjectDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    StartDate = p.StartDate,
                    TargetEndDate = p.TargetEndDate,
                    IsActive = p.IsActive,
                    IssueCount = p.Issues.Count
                })
                .FirstOrDefaultAsync();

            if (project == null)
                return NotFound(new { message = $"Project with ID {id} not found." });

            return Ok(project);
        }

        /// <summary>Creates a new project</summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ProjectDto>> CreateProject([FromBody] CreateProjectDto dto)
        {
            if (dto.TargetEndDate <= dto.StartDate)
                return BadRequest(new { message = "TargetEndDate must be after StartDate." });

            var project = new Project
            {
                Name = dto.Name,
                Description = dto.Description,
                StartDate = dto.StartDate,
                TargetEndDate = dto.TargetEndDate,
                IsActive = dto.IsActive
            };

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            var responseDto = new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                StartDate = project.StartDate,
                TargetEndDate = project.TargetEndDate,
                IsActive = project.IsActive,
                IssueCount = 0
            };

            return CreatedAtAction(nameof(GetProject), new { id = project.Id }, responseDto);
        }

        /// <summary>Updates an existing project</summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProjectDto>> UpdateProject(int id, [FromBody] UpdateProjectDto dto)
        {
            var project = await _context.Projects.FindAsync(id);

            if (project == null)
                return NotFound(new { message = $"Project with ID {id} not found." });

            if (dto.TargetEndDate <= dto.StartDate)
                return BadRequest(new { message = "TargetEndDate must be after StartDate." });

            project.Name = dto.Name;
            project.Description = dto.Description;
            project.StartDate = dto.StartDate;
            project.TargetEndDate = dto.TargetEndDate;
            project.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();

            var responseDto = new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                StartDate = project.StartDate,
                TargetEndDate = project.TargetEndDate,
                IsActive = project.IsActive,
                IssueCount = await _context.Issues.CountAsync(i => i.ProjectId == id)
            };

            return Ok(responseDto);
        }

        /// <summary>Deletes a project (only if it has no issues)</summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteProject(int id)
        {
            var project = await _context.Projects
                .Include(p => p.Issues)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (project == null)
                return NotFound(new { message = $"Project with ID {id} not found." });

            if (project.Issues.Any())
                return BadRequest(new
                {
                    message = $"Cannot delete project '{project.Name}' because it has {project.Issues.Count} issue(s). Please delete all issues first."
                });

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}