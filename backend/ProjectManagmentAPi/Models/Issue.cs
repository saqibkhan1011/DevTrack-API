using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ProjectManagementAPI.Models.Enums;

namespace ProjectManagementAPI.Models
{
    public class Issue
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(300)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        // Stored as integer in DB (0, 1, 2, 3)
        public IssueStatus Status { get; set; } = IssueStatus.ToDo;

        public Priority Priority { get; set; } = Priority.Medium;

        // Foreign Key — links this issue to a project
        public int ProjectId { get; set; }

        // Navigation Property — gives us access to the full Project object
        [ForeignKey("ProjectId")]
        public Project? Project { get; set; }
    }
}