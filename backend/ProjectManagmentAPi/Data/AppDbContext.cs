using Microsoft.EntityFrameworkCore;
using ProjectManagementAPI.Models;

namespace ProjectManagementAPI.Data
{
    public class AppDbContext : DbContext
    {
        // Constructor — receives database configuration from Program.cs
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // DbSet = one DbSet per entity = one table in the database
        public DbSet<Project> Projects { get; set; }
        public DbSet<Issue> Issues { get; set; }

        // OnModelCreating lets us configure the schema with code (Fluent API)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure the Project entity
            modelBuilder.Entity<Project>(entity =>
            {
                entity.HasKey(p => p.Id);   // Primary key

                entity.Property(p => p.Name)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(p => p.Description)
                      .HasMaxLength(2000);

                // One Project has many Issues
                // When project is deleted, delete its issues too (cascade)
                entity.HasMany(p => p.Issues)
                      .WithOne(i => i.Project)
                      .HasForeignKey(i => i.ProjectId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure the Issue entity
            modelBuilder.Entity<Issue>(entity =>
            {
                entity.HasKey(i => i.Id);

                entity.Property(i => i.Title)
                      .IsRequired()
                      .HasMaxLength(300);

                entity.Property(i => i.Description)
                      .HasMaxLength(2000);

                // Store enum as integer in database
                entity.Property(i => i.Status)
                      .HasConversion<int>();

                entity.Property(i => i.Priority)
                      .HasConversion<int>();
            });

            // Seed some initial data so we can test immediately
            modelBuilder.Entity<Project>().HasData(
                new Project
                {
                    Id = 1,
                    Name = "Website Redesign",
                    Description = "Complete overhaul of company website",
                    StartDate = new DateTime(2025, 1, 1),
                    TargetEndDate = new DateTime(2025, 6, 30),
                    IsActive = true
                },
                new Project
                {
                    Id = 2,
                    Name = "Mobile App MVP",
                    Description = "Build the first version of the mobile application",
                    StartDate = new DateTime(2025, 2, 1),
                    TargetEndDate = new DateTime(2025, 8, 31),
                    IsActive = true
                }
            );

            modelBuilder.Entity<Issue>().HasData(
                new Issue
                {
                    Id = 1,
                    Title = "Design homepage mockup",
                    Description = "Create Figma mockup for the new homepage",
                    Status = Models.Enums.IssueStatus.InProgress,
                    Priority = Models.Enums.Priority.High,
                    ProjectId = 1
                },
                new Issue
                {
                    Id = 2,
                    Title = "Setup CI/CD pipeline",
                    Description = "Configure GitHub Actions for automated deployments",
                    Status = Models.Enums.IssueStatus.ToDo,
                    Priority = Models.Enums.Priority.Medium,
                    ProjectId = 1
                },
                new Issue
                {
                    Id = 3,
                    Title = "User authentication module",
                    Description = "Implement JWT-based login and registration",
                    Status = Models.Enums.IssueStatus.ToDo,
                    Priority = Models.Enums.Priority.Critical,
                    ProjectId = 2
                }
            );
        }
    }
}