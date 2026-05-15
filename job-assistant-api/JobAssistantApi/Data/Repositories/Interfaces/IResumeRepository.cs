using JobAssistantApi.Data.Entities;

namespace JobAssistantApi.Data.Repositories.Interfaces;

public interface IResumeRepository
{
    Task<Resume?> GetByIdAsync(int id);
    Task<Resume> AddAsync(Resume resume);
}
