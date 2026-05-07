using System.ComponentModel.DataAnnotations;

namespace ProjectManagementAPI.DTOs
{
    // What we RETURN to the client when they ask for a project
    public class ProjectDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime TargetEndDate { get; set; }
        public bool IsActive { get; set; }
        public int IssueCount { get; set; }  // Computed field — handy for lists
    }

    // What the client sends when CREATING a project
    public class CreateProjectDto
    {
        [Required(ErrorMessage = "Project name is required")]
        [MaxLength(200, ErrorMessage = "Name cannot exceed 200 characters")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Target end date is required")]
        public DateTime TargetEndDate { get; set; }

        public bool IsActive { get; set; } = true;
    }

    // What the client sends when UPDATING a project
    public class UpdateProjectDto
    {
        [Required(ErrorMessage = "Project name is required")]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime TargetEndDate { get; set; }

        public bool IsActive { get; set; }
    }
}