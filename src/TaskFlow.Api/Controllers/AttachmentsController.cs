using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Abstractions.Services;
using TaskFlow.Application.Tasks.Dtos;

namespace TaskFlow.Api.Controllers;

public class AttachmentsController : ApiControllerBase
{
    private readonly IAttachmentService _attachmentService;

    public AttachmentsController(IAttachmentService attachmentService)
    {
        _attachmentService = attachmentService;
    }

    [HttpGet("/api/tasks/{taskId:guid}/attachments")]
    public async Task<ActionResult<IReadOnlyCollection<TaskAttachmentDto>>> GetByTask(Guid taskId, CancellationToken cancellationToken)
    {
        var requesterId = GetUserId();
        var isAdmin = IsAdmin();
        var attachments = await _attachmentService.GetByTaskAsync(taskId, requesterId, isAdmin, cancellationToken);
        return Ok(attachments);
    }

    [HttpPost("/api/tasks/{taskId:guid}/attachments")]
    [RequestSizeLimit(104857600)] // 100 MB
    public async Task<ActionResult<TaskAttachmentDto>> Upload(Guid taskId, IFormFile file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest("File is required.");
        }

        var requesterId = GetUserId();
        var isAdmin = IsAdmin();

        await using var stream = file.OpenReadStream();
        var attachment = await _attachmentService.UploadAsync(taskId, file.FileName, stream, file.Length, requesterId, isAdmin, cancellationToken);

        return CreatedAtAction(nameof(GetByTask), new { taskId }, attachment);
    }

    [HttpGet("{id:guid}/download")]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
    {
        var requesterId = GetUserId();
        var isAdmin = IsAdmin();
        var (content, contentType, fileName) = await _attachmentService.DownloadAsync(id, requesterId, isAdmin, cancellationToken);
        return File(content, contentType, fileName);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var requesterId = GetUserId();
        var isAdmin = IsAdmin();
        await _attachmentService.DeleteAsync(id, requesterId, isAdmin, cancellationToken);
        return NoContent();
    }
}
