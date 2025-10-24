using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Abstractions.Services;
using TaskFlow.Application.Common.Pagination;
using TaskFlow.Application.Projects.Dtos;

namespace TaskFlow.Api.Controllers;

public class ProjectsController : ApiControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ProjectDto>>> Search([FromQuery] string? searchTerm, [FromQuery] Guid? ownerId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var requesterId = GetUserId();
        var isAdmin = IsAdmin();
        var pagination = new PaginationQuery(page, pageSize);

        var result = await _projectService.SearchAsync(searchTerm, ownerId, pagination, requesterId, isAdmin, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProjectDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var requesterId = GetUserId();
        var isAdmin = IsAdmin();
        var project = await _projectService.GetByIdAsync(id, requesterId, isAdmin, cancellationToken);
        return Ok(project);
    }

    [HttpPost]
    public async Task<ActionResult<ProjectDto>> Create([FromBody] CreateProjectRequest request, CancellationToken cancellationToken)
    {
        var ownerId = GetUserId();
        var project = await _projectService.CreateAsync(ownerId, request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = project.Id }, project);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProjectDto>> Update(Guid id, [FromBody] UpdateProjectRequest request, CancellationToken cancellationToken)
    {
        var requesterId = GetUserId();
        var isAdmin = IsAdmin();
        var project = await _projectService.UpdateAsync(id, request, requesterId, isAdmin, cancellationToken);
        return Ok(project);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var requesterId = GetUserId();
        var isAdmin = IsAdmin();
        await _projectService.DeleteAsync(id, requesterId, isAdmin, cancellationToken);
        return NoContent();
    }
}
