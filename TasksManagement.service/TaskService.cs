using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TasksManagement.core.Models;
using TasksManagement.core.Repositories;
using TasksManagement.core.Services;

namespace TasksManagement.service
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _TaskRepository;

        public TaskService(ITaskRepository TaskRepository)
        {
            _TaskRepository = TaskRepository;
        }

        public async Task<List<TaskItem>> GetAllAsync()
        {
            return await _TaskRepository.GetAllAsync();
        }

        public async Task<TaskItem> GetByIdAsync(int id)
        {
            return await _TaskRepository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(TaskItem task)
        {
            await _TaskRepository.UpdateAsync(task);
            await _TaskRepository.SaveAsync();
        }

        public async Task AddAsync(TaskItem task)
        {
            await _TaskRepository.AddAsync(task);
            await _TaskRepository.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _TaskRepository.DeleteAsync(id);
            await _TaskRepository.SaveAsync();
        }
    }
}
