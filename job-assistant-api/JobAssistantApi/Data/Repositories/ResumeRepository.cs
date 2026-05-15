using JobAssistantApi.Data.Entities;
using JobAssistantApi.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JobAssistantApi.Data.Repositories;

public class ResumeRepository(AppDbContext db) : IResumeRepository
{
    public async Task<Resume?> GetByIdAsync(int id) =>
        await db.Resumes.FindAsync(id);

    public async Task<Resume> AddAsync(Resume resume)
    {
        db.Resumes.Add(resume);
        await db.SaveChangesAsync();
        return resume;
    }
}
