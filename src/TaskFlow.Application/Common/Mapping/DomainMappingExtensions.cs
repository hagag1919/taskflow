using TaskFlow.Application.Comments.Dtos;
using TaskFlow.Application.Projects.Dtos;
using TaskFlow.Application.Tasks.Dtos;
using TaskFlow.Application.Users.Dtos;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Common.Mapping;

public static class DomainMappingExtensions
{
    public static UserDto ToDto(this User user)
    {
        return new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role.ToString(),
            CreatedAt = user.CreatedAt
        };
    }

    public static ProjectDto ToDto(this Project project)
    {
        return new ProjectDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            OwnerId = project.OwnerId,
            OwnerName = project.Owner?.FullName ?? string.Empty,
            CreatedAt = project.CreatedAt,
            Tasks = project.Tasks.Select(t => t.ToSummaryDto()).ToArray()
        };
    }

    public static TaskDto ToDto(this ProjectTask task)
    {
        return new TaskDto
        {
            Id = task.Id,
            ProjectId = task.ProjectId,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status.ToString(),
            DueDate = task.DueDate,
            AssigneeId = task.AssigneeId,
            AssigneeName = task.Assignee?.FullName,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt,
            Comments = task.Comments.Select(c => c.ToDto()).ToArray(),
            Attachments = task.Attachments.Select(a => a.ToDto()).ToArray()
        };
    }

    public static TaskSummaryDto ToSummaryDto(this ProjectTask task)
    {
        return new TaskSummaryDto
        {
            Id = task.Id,
            Title = task.Title,
            Status = task.Status.ToString(),
            DueDate = task.DueDate,
            AssigneeId = task.AssigneeId,
            AssigneeName = task.Assignee?.FullName,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt,
            Comments = task.Comments.Select(c => c.ToDto()).ToArray()
        };
    }

    public static CommentDto ToDto(this Comment comment)
    {
        return new CommentDto
        {
            Id = comment.Id,
            TaskId = comment.TaskId,
            AuthorId = comment.AuthorId,
            AuthorName = comment.Author?.FullName ?? string.Empty,
            Body = comment.Body,
            CreatedAt = comment.CreatedAt
        };
    }

    public static TaskAttachmentDto ToDto(this TaskAttachment attachment)
    {
        return new TaskAttachmentDto
        {
            Id = attachment.Id,
            FileName = attachment.FileName,
            FilePath = attachment.FilePath,
            FileSize = attachment.FileSize,
            CreatedAt = attachment.CreatedAt
        };
    }
}
