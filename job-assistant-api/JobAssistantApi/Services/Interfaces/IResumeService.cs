using JobAssistantApi.Models.Requests;
using JobAssistantApi.Models.Responses;

namespace JobAssistantApi.Services.Interfaces;

public interface IResumeService
{
    Task<ResumeResponse> UploadAsync(IFormFile file);
    Task<ResumeAnalysisResponse> AnalyzeAsync(int resumeId, ResumeAnalysisRequest request);
}
