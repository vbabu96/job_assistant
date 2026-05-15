using System.Text.Json;
using JobAssistantApi.Data.Entities;
using JobAssistantApi.Data.Repositories.Interfaces;
using JobAssistantApi.Models.Requests;
using JobAssistantApi.Models.Responses;
using JobAssistantApi.Services.Interfaces;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace JobAssistantApi.Services;

public class ResumeService(IResumeRepository resumeRepo, IResumeAnalysisRepository analysisRepo, Kernel kernel, IDocumentParser documentParser) : IResumeService
{
    public async Task<ResumeResponse> UploadAsync(IFormFile file)
    {
        var content = documentParser.ExtractText(file);

        var resume = new Resume
        {
            FileName = file.FileName,
            Content = content
        };

        await resumeRepo.AddAsync(resume);
        return new ResumeResponse(resume.Id, resume.FileName, resume.CreatedAt);
    }

    public async Task<ResumeAnalysisResponse> AnalyzeAsync(int resumeId, ResumeAnalysisRequest request)
    {
        var resume = await resumeRepo.GetByIdAsync(resumeId)
            ?? throw new KeyNotFoundException($"Resume {resumeId} not found.");

        var chat = kernel.GetRequiredService<IChatCompletionService>();
        var history = new ChatHistory();

        history.AddSystemMessage(
            "You are an expert resume reviewer. Analyze resumes and return ONLY a JSON object with no markdown or extra text.");

        history.AddUserMessage($$"""
            Analyze this resume and return a JSON object with this exact structure:
            {
              "strengths": ["..."],
              "weaknesses": ["..."],
              "suggestions": ["..."],
              "overallScore": 0.0
            }

            Resume:
            {{resume.Content}}
            """);

        // ResponseFormat = "json_object" tells OpenAI to guarantee valid JSON output
#pragma warning disable SKEXP0010
        var settings = new OpenAIPromptExecutionSettings { ResponseFormat = "json_object" };
#pragma warning restore SKEXP0010

        var response = await chat.GetChatMessageContentAsync(history, settings);

        var result = JsonSerializer.Deserialize<AnalysisResult>(response.Content!,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidOperationException("Failed to parse analysis response.");

        var analysis = new ResumeAnalysis
        {
            ResumeId = resumeId,
            Strengths = result.Strengths,
            Weaknesses = result.Weaknesses,
            Suggestions = result.Suggestions,
            OverallScore = result.OverallScore
        };

        await analysisRepo.AddAsync(analysis);

        return new ResumeAnalysisResponse(
            analysis.Id,
            analysis.ResumeId,
            analysis.Strengths,
            analysis.Weaknesses,
            analysis.Suggestions,
            analysis.OverallScore,
            analysis.CreatedAt
        );
    }

    private record AnalysisResult(
        List<string> Strengths,
        List<string> Weaknesses,
        List<string> Suggestions,
        double OverallScore
    );
}
