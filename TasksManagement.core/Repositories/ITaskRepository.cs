
using TasksManagement.core.Models;

namespace TasksManagement.core.Repositories
{
    public interface ITaskRepository
    {
        public Task<List<TaskItem>> GetAllAsync();
        public Task<TaskItem> GetByIdAsync(int id);
        public Task<TaskItem> AddAsync(TaskItem task);
        public Task<TaskItem> UpdateAsync(TaskItem task);
        public Task DeleteAsync(int id);
        public Task SaveAsync();
    }
}
