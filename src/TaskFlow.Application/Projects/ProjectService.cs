using TaskFlow.Application.Abstractions.Persistence;
using TaskFlow.Application.Abstractions.Services;
using TaskFlow.Application.Common.Exceptions;
using TaskFlow.Application.Common.Mapping;
using TaskFlow.Application.Common.Pagination;
using TaskFlow.Application.Projects.Dtos;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Projects;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProjectService(
        IProjectRepository projectRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork)
    {
        _projectRepository = projectRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ProjectDto> CreateAsync(Guid ownerId, CreateProjectRequest request, CancellationToken cancellationToken = default)
    {
        var owner = await _userRepository.GetByIdAsync(ownerId, cancellationToken)
                    ?? throw new NotFoundException($"Owner '{ownerId}' was not found.");

        var project = new Project
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            OwnerId = ownerId,
            Owner = owner,
            CreatedAt = DateTime.UtcNow
        };

        await _projectRepository.AddAsync(project, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return project.ToDto();
    }

    public async Task<ProjectDto> UpdateAsync(Guid projectId, UpdateProjectRequest request, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdWithDetailsAsync(projectId, cancellationToken)
                      ?? throw new NotFoundException($"Project '{projectId}' was not found.");

        EnsureProjectAccess(project, requesterId, isAdmin);

        project.Name = request.Name.Trim();
        project.Description = request.Description?.Trim();
        project.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return project.ToDto();
    }

    public async Task DeleteAsync(Guid projectId, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdAsync(projectId, cancellationToken)
                      ?? throw new NotFoundException($"Project '{projectId}' was not found.");

        EnsureProjectAccess(project, requesterId, isAdmin);

        _projectRepository.Remove(project);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<ProjectDto> GetByIdAsync(Guid projectId, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdWithDetailsAsync(projectId, cancellationToken)
                      ?? throw new NotFoundException($"Project '{projectId}' was not found.");

        EnsureProjectAccess(project, requesterId, isAdmin);

        return project.ToDto();
    }

    public async Task<PagedResult<ProjectDto>> SearchAsync(string? searchTerm, Guid? ownerId, PaginationQuery pagination, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        if (!isAdmin)
        {
            ownerId = requesterId;
        }

        var (items, totalCount) = await _projectRepository.SearchAsync(searchTerm, ownerId, pagination, cancellationToken);

        var mapped = items.Select(p => p.ToDto()).ToArray();

        return new PagedResult<ProjectDto>(mapped, totalCount, pagination.Page, pagination.PageSize);
    }

    private static void EnsureProjectAccess(Project project, Guid requesterId, bool isAdmin)
    {
        if (isAdmin || project.OwnerId == requesterId)
        {
            return;
        }

        throw new ForbiddenException("You do not have permission to access this project.");
    }
}
