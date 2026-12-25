using Microsoft.AspNetCore.Mvc;
using voice_notes_dotnet.Dtos;
using voice_notes_dotnet.Services;

namespace voice_notes_dotnet.Controllers;

[ApiController]
[Route("api/recordings")]
public class RecordingsController : ControllerBase
{
    private readonly IRecordingService _recordingService;

    public RecordingsController(IRecordingService recordingService)
    {
        _recordingService = recordingService;
    }

    [HttpPost]
    public async Task<ActionResult<RecordingResponse>> Insert(
        [FromBody] RecordingInsertRequest request,
        CancellationToken cancellationToken)
    {
        var created = await _recordingService.InsertAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RecordingResponse>>> List(
        [FromQuery] RecordingQueryParams query,
        CancellationToken cancellationToken)
    {
        var recordings = await _recordingService.ListAsync(query, cancellationToken);
        return Ok(recordings);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<RecordingResponse>> Get(long id, CancellationToken cancellationToken)
    {
        var recording = await _recordingService.GetAsync(id, cancellationToken);
        return Ok(recording);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<RecordingResponse>> Update(
        long id,
        [FromBody] RecordingUpdateRequest request,
        CancellationToken cancellationToken)
    {
        var recording = await _recordingService.UpdateAsync(id, request, cancellationToken);
        return Ok(recording);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await _recordingService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
