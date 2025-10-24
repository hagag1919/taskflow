using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Abstractions.Services;
using TaskFlow.Application.Common.Pagination;
using TaskFlow.Application.Tasks.Dtos;

namespace TaskFlow.Api.Controllers;

public class TasksController : ApiControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet("/api/projects/{projectId:guid}/tasks")]
    public async Task<ActionResult<PagedResult<TaskSummaryDto>>> Search(Guid projectId, [FromQuery] string? status, [FromQuery] DateTime? dueBefore, [FromQuery] DateTime? dueAfter, [FromQuery] string? searchTerm, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var filter = new TaskFilterQuery(page, pageSize)
        {
            Status = status,
            DueBefore = dueBefore,
            DueAfter = dueAfter,
            SearchTerm = searchTerm
        };

        var requesterId = GetUserId();
        var isAdmin = IsAdmin();

        var result = await _taskService.SearchAsync(projectId, filter, requesterId, isAdmin, cancellationToken);
        return Ok(result);
    }

    [HttpPost("/api/projects/{projectId:guid}/tasks")]
    public async Task<ActionResult<TaskDto>> Create(Guid projectId, [FromBody] CreateTaskRequest request, CancellationToken cancellationToken)
    {
        var requesterId = GetUserId();
        var isAdmin = IsAdmin();
        var task = await _taskService.CreateAsync(projectId, requesterId, isAdmin, request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TaskDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var requesterId = GetUserId();
        var isAdmin = IsAdmin();
        var task = await _taskService.GetByIdAsync(id, requesterId, isAdmin, cancellationToken);
        return Ok(task);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TaskDto>> Update(Guid id, [FromBody] UpdateTaskRequest request, CancellationToken cancellationToken)
    {
        var requesterId = GetUserId();
        var isAdmin = IsAdmin();
        var task = await _taskService.UpdateAsync(id, requesterId, isAdmin, request, cancellationToken);
        return Ok(task);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var requesterId = GetUserId();
        var isAdmin = IsAdmin();
        await _taskService.DeleteAsync(id, requesterId, isAdmin, cancellationToken);
        return NoContent();
    }
}
