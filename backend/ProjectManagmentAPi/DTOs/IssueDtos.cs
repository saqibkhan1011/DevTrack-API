using System.ComponentModel.DataAnnotations;
using ProjectManagementAPI.Models.Enums;

namespace ProjectManagementAPI.DTOs
{
    // What we RETURN to the client
    public class IssueDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = string.Empty;    // "ToDo", "InProgress", etc.
        public string Priority { get; set; } = string.Empty;  // "Low", "Medium", etc.
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty; // useful context for clients
    }

    // What the client sends when CREATING an issue
    public class CreateIssueDto
    {
        [Required(ErrorMessage = "Issue title is required")]
        [MaxLength(300)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        public IssueStatus Status { get; set; } = IssueStatus.ToDo;

        public Priority Priority { get; set; } = Priority.Medium;

        [Required(ErrorMessage = "ProjectId is required")]
        public int ProjectId { get; set; }
    }

    // What the client sends when UPDATING an issue
    public class UpdateIssueDto
    {
        [Required(ErrorMessage = "Issue title is required")]
        [MaxLength(300)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        public IssueStatus Status { get; set; }

        public Priority Priority { get; set; }
    }
}