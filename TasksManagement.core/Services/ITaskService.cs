
using TasksManagement.core.Models;

namespace TasksManagement.core.Services
{
    public interface ITaskService
    {
        public Task<List<TaskItem>> GetAllAsync();
        public Task<TaskItem> GetByIdAsync(int id);
        public Task AddAsync(TaskItem task);
        public Task UpdateAsync(TaskItem task);
        public Task DeleteAsync(int id);
    }
}
