using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Abstractions.Services;
using TaskFlow.Application.Comments.Dtos;
using TaskFlow.Application.Common.Pagination;

namespace TaskFlow.Api.Controllers;

public class CommentsController : ApiControllerBase
{
    private readonly ICommentService _commentService;

    public CommentsController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    [HttpGet("/api/tasks/{taskId:guid}/comments")]
    public async Task<ActionResult<PagedResult<CommentDto>>> GetByTask(Guid taskId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var requesterId = GetUserId();
        var isAdmin = IsAdmin();
        var pagination = new PaginationQuery(page, pageSize);

        var result = await _commentService.GetByTaskAsync(taskId, pagination, requesterId, isAdmin, cancellationToken);
        return Ok(result);
    }

    [HttpPost("/api/tasks/{taskId:guid}/comments")]
    public async Task<ActionResult<CommentDto>> Create(Guid taskId, [FromBody] CreateCommentRequest request, CancellationToken cancellationToken)
    {
        var requesterId = GetUserId();
        var comment = await _commentService.CreateAsync(taskId, requesterId, request, cancellationToken);
        return CreatedAtAction(nameof(GetByTask), new { taskId, page = 1, pageSize = 20 }, comment);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var requesterId = GetUserId();
        var isAdmin = IsAdmin();
        await _commentService.DeleteAsync(id, requesterId, isAdmin, cancellationToken);
        return NoContent();
    }
}
