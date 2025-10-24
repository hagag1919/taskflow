using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Entities;

public class User : AuditableEntity
{
    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.User;

    public ICollection<Project> OwnedProjects { get; set; } = new List<Project>();

    public ICollection<ProjectTask> AssignedTasks { get; set; } = new List<ProjectTask>();

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
