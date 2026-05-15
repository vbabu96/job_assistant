using JobAssistantApi.Controllers;
using JobAssistantApi.Models.Responses;
using JobAssistantApi.Services.Interfaces;
using JobAssistantApi.Tests.Helpers;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace JobAssistantApi.Tests.Controllers;

public class ResumeControllerTests
{
    private readonly Mock<IResumeService> _service = new();
    private ResumeController CreateSut() => new(_service.Object);

    [Fact]
    public async Task Upload_NullFile_ReturnsBadRequest()
    {
        var result = await CreateSut().Upload(null!);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Upload_UnsupportedFileType_ReturnsBadRequest()
    {
        var file = FormFileHelper.Create("data"u8.ToArray(), "resume.txt");
        _service.Setup(s => s.UploadAsync(file)).ThrowsAsync(new NotSupportedException("not supported"));

        var result = await CreateSut().Upload(file);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Upload_ValidFile_ReturnsCreated()
    {
        var file = FormFileHelper.Create("data"u8.ToArray(), "resume.docx");
        var response = new ResumeResponse(1, "resume.docx", DateTime.UtcNow);
        _service.Setup(s => s.UploadAsync(file)).ReturnsAsync(response);

        var result = await CreateSut().Upload(file);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(response, created.Value);
    }

    [Fact]
    public async Task Analyze_UnknownId_ReturnsNotFound()
    {
        _service.Setup(s => s.AnalyzeAsync(99, It.IsAny<JobAssistantApi.Models.Requests.ResumeAnalysisRequest>()))
            .ThrowsAsync(new KeyNotFoundException("Resume 99 not found."));

        var result = await CreateSut().Analyze(99, new());

        Assert.IsType<NotFoundObjectResult>(result);
    }
}
