using TasksManagement.core.Models;
namespace TasksManagement.core.Repositories
{
    public interface ISubjectRepository
    {
        public Task<List<Subject>> GetAllAsync();
        public Task<Subject> GetByIdAsync(int id);
        public Task<Subject> AddAsync(Subject subject);
        public Task<Subject> UpdateAsync(Subject subject);
        public Task DeleteAsync(int id);
        public Task SaveAsync();
    }
}
