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

        history.AddSystemMessage("""
            You are a technical resume coach. Analyze resumes and return ONLY a JSON object with no markdown or extra text.
            The resume may be messy or poorly formatted — do your best to interpret it.
            Your rewrites must be technically honest: never invent specific numbers or outcomes.
            Instead, use placeholders like [X%], [N users], [team size] to show the candidate where they need to fill in real data.
            """);

        history.AddUserMessage($$"""
            Analyze this resume and return a JSON object with this exact structure:
            {
              "strengths": ["..."],
              "weaknesses": ["..."],
              "suggestions": ["..."],
              "rewrittenSections": [
                {
                  "original": "exact weak text copied from the resume",
                  "rewritten": "your improved version of that text",
                  "reason": "brief explanation of what was wrong and what was improved"
                }
              ],
              "overallScore": 0.0
            }

            For rewrittenSections: identify 2-4 of the weakest lines or bullet points. Copy the original text exactly. Then rewrite it following these rules strictly:
            1. Add a measurable outcome or metric where one is missing — use a placeholder like [X%], [N users], [$amount] if the real number isn't in the resume. Never make up a real number.
            2. Show the business or team impact of the work, not just the activity. E.g. "built a dashboard" → "built a dashboard that [reduced manual reporting time by X hours/week] for [N] engineers".
            3. Do NOT just rephrase in better English — the technical substance must change.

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
            RewrittenSections = result.RewrittenSections,
            OverallScore = result.OverallScore
        };

        await analysisRepo.AddAsync(analysis);

        return new ResumeAnalysisResponse(
            analysis.Id,
            analysis.ResumeId,
            analysis.Strengths,
            analysis.Weaknesses,
            analysis.Suggestions,
            analysis.RewrittenSections,
            analysis.OverallScore,
            analysis.CreatedAt
        );
    }

    private record AnalysisResult(
        List<string> Strengths,
        List<string> Weaknesses,
        List<string> Suggestions,
        List<RewrittenSection> RewrittenSections,
        double OverallScore
    );
}
