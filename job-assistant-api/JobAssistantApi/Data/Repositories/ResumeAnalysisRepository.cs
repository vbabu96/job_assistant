using JobAssistantApi.Data.Entities;
using JobAssistantApi.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JobAssistantApi.Data.Repositories;

public class ResumeAnalysisRepository(AppDbContext db) : IResumeAnalysisRepository
{
    public async Task<ResumeAnalysis> AddAsync(ResumeAnalysis analysis)
    {
        db.ResumeAnalyses.Add(analysis);
        await db.SaveChangesAsync();
        return analysis;
    }

    public async Task<List<ResumeAnalysis>> GetByResumeIdAsync(int resumeId) =>
        await db.ResumeAnalyses
            .Where(a => a.ResumeId == resumeId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
}
