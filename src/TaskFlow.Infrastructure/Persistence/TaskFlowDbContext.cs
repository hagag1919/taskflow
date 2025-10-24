using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;
using DomainTaskStatus = TaskFlow.Domain.Enums.TaskStatus;

namespace TaskFlow.Infrastructure.Persistence;

public class TaskFlowDbContext : DbContext
{
    public TaskFlowDbContext(DbContextOptions<TaskFlowDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Project> Projects => Set<Project>();

    public DbSet<ProjectTask> Tasks => Set<ProjectTask>();

    public DbSet<Comment> Comments => Set<Comment>();

    public DbSet<TaskAttachment> Attachments => Set<TaskAttachment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureUsers(modelBuilder);
        ConfigureProjects(modelBuilder);
        ConfigureTasks(modelBuilder);
        ConfigureComments(modelBuilder);
        ConfigureAttachments(modelBuilder);
    }

    private static void ConfigureUsers(ModelBuilder modelBuilder)
    {
        var user = modelBuilder.Entity<User>();

        user.HasKey(u => u.Id);
        user.Property(u => u.FullName).HasMaxLength(120).IsRequired();
        user.Property(u => u.Email).HasMaxLength(256).IsRequired();
        user.HasIndex(u => u.Email).IsUnique();
        user.Property(u => u.PasswordHash).IsRequired();
        user.Property(u => u.Role).HasConversion<string>().HasMaxLength(20).HasDefaultValue(UserRole.User);
    }

    private static void ConfigureProjects(ModelBuilder modelBuilder)
    {
        var project = modelBuilder.Entity<Project>();

        project.HasKey(p => p.Id);
        project.Property(p => p.Name).HasMaxLength(200).IsRequired();
        project.Property(p => p.Description).HasMaxLength(2000);
        project.HasOne(p => p.Owner)
            .WithMany(u => u.OwnedProjects)
            .HasForeignKey(p => p.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureTasks(ModelBuilder modelBuilder)
    {
        var task = modelBuilder.Entity<ProjectTask>();

        task.HasKey(t => t.Id);
        task.Property(t => t.Title).HasMaxLength(200).IsRequired();
        task.Property(t => t.Description).HasMaxLength(4000);
    task.Property(t => t.Status).HasConversion<string>().HasMaxLength(20).HasDefaultValue(DomainTaskStatus.ToDo);
        task.Property(t => t.DueDate);
        task.HasOne(t => t.Project)
            .WithMany(p => p.Tasks)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);
        task.HasOne(t => t.Assignee)
            .WithMany(u => u.AssignedTasks)
            .HasForeignKey(t => t.AssigneeId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureComments(ModelBuilder modelBuilder)
    {
        var comment = modelBuilder.Entity<Comment>();

        comment.HasKey(c => c.Id);
        comment.Property(c => c.Body).HasMaxLength(2000).IsRequired();
        comment.HasOne(c => c.Task)
            .WithMany(t => t.Comments)
            .HasForeignKey(c => c.TaskId)
            .OnDelete(DeleteBehavior.Cascade);
        comment.HasOne(c => c.Author)
            .WithMany(u => u.Comments)
            .HasForeignKey(c => c.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureAttachments(ModelBuilder modelBuilder)
    {
        var attachment = modelBuilder.Entity<TaskAttachment>();

        attachment.HasKey(a => a.Id);
        attachment.Property(a => a.FileName).HasMaxLength(260).IsRequired();
        attachment.Property(a => a.FilePath).HasMaxLength(1024).IsRequired();
        attachment.HasOne(a => a.Task)
            .WithMany(t => t.Attachments)
            .HasForeignKey(a => a.TaskId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
