using TasksManagement.core.Models;

namespace TasksManagement.core.Services
{
    public interface ISubjectService
    {
        public Task<List<Subject>> GetAllAsync();
        public Task<Subject> GetByIdAsync(int id);
        public Task AddAsync(Subject subject);
        public Task UpdateAsync(Subject subject);
        public Task DeleteAsync(int id);
    }
}
