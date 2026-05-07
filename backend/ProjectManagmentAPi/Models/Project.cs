using System.ComponentModel.DataAnnotations;

namespace ProjectManagementAPI.Models
{
    public class Project
    {
        // Primary Key — EF Core recognizes "Id" automatically
        public int Id { get; set; }

        // [Required] tells EF Core this column cannot be NULL
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }   // ? means nullable

        public DateTime StartDate { get; set; }

        public DateTime TargetEndDate { get; set; }

        public bool IsActive { get; set; } = true;  // default: active

        // Navigation Property — tells EF Core about the relationship
        // One Project has many Issues
        public ICollection<Issue> Issues { get; set; } = new List<Issue>();
    }
}