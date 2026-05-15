using JobAssistantApi.Data.Entities;

namespace JobAssistantApi.Data.Repositories.Interfaces;

public interface IResumeAnalysisRepository
{
    Task<ResumeAnalysis> AddAsync(ResumeAnalysis analysis);
    Task<List<ResumeAnalysis>> GetByResumeIdAsync(int resumeId);
}
