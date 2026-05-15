using JobAssistantApi.Data.Entities;
using JobAssistantApi.Data.Repositories.Interfaces;
using JobAssistantApi.Models.Requests;
using JobAssistantApi.Services;
using JobAssistantApi.Services.Interfaces;
using JobAssistantApi.Tests.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.SemanticKernel;
using Moq;

namespace JobAssistantApi.Tests.Services;

public class ResumeServiceTests
{
    private readonly Mock<IResumeRepository> _resumeRepo = new();
    private readonly Mock<IResumeAnalysisRepository> _analysisRepo = new();
    private readonly Mock<IDocumentParser> _parser = new();

    private ResumeService CreateSut(Kernel? kernel = null)
    {
        kernel ??= Kernel.CreateBuilder().Build();
        return new ResumeService(_resumeRepo.Object, _analysisRepo.Object, kernel, _parser.Object);
    }

    [Fact]
    public async Task UploadAsync_CallsParserAndSavesResume()
    {
        var file = FormFileHelper.Create("fake"u8.ToArray(), "my-cv.docx");
        _parser.Setup(p => p.ExtractText(file)).Returns("extracted text");
        _resumeRepo.Setup(r => r.AddAsync(It.IsAny<Resume>())).ReturnsAsync((Resume r) => r);

        var sut = CreateSut();
        var result = await sut.UploadAsync(file);

        _parser.Verify(p => p.ExtractText(file), Times.Once);
        _resumeRepo.Verify(r => r.AddAsync(It.Is<Resume>(rv =>
            rv.FileName == "my-cv.docx" &&
            rv.Content == "extracted text"
        )), Times.Once);
        Assert.Equal("my-cv.docx", result.FileName);
    }

    [Fact]
    public async Task UploadAsync_WhenParserThrows_PropagatesException()
    {
        var file = FormFileHelper.Create("fake"u8.ToArray(), "resume.txt");
        _parser.Setup(p => p.ExtractText(file)).Throws<NotSupportedException>();

        var sut = CreateSut();

        await Assert.ThrowsAsync<NotSupportedException>(() => sut.UploadAsync(file));
        _resumeRepo.Verify(r => r.AddAsync(It.IsAny<Resume>()), Times.Never);
    }

    [Fact]
    public async Task AnalyzeAsync_UnknownResumeId_ThrowsKeyNotFoundException()
    {
        _resumeRepo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Resume?)null);

        var sut = CreateSut();

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            sut.AnalyzeAsync(99, new ResumeAnalysisRequest()));
    }
}
