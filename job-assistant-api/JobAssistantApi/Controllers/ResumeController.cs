using JobAssistantApi.Models.Requests;
using JobAssistantApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JobAssistantApi.Controllers;

[ApiController]
[Route("resume")]
public class ResumeController(IResumeService resumeService) : ControllerBase
{
    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { error = "No file provided." });

        try
        {
            var result = await resumeService.UploadAsync(file);
            return CreatedAtAction(nameof(Analyze), new { id = result.Id }, result);
        }
        catch (NotSupportedException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id}/analyze")]
    public async Task<IActionResult> Analyze(int id, [FromBody] ResumeAnalysisRequest request)
    {
        try
        {
            var result = await resumeService.AnalyzeAsync(id, request);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }
}
