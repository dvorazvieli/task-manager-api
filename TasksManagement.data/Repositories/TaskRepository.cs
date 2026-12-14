using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TasksManagement.core.Models;
using TasksManagement.core.Repositories;

namespace TasksManagement.data.Repositories
{
    public class TaskRepository: ITaskRepository
    {
        private readonly DataContext _context;
        public TaskRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<List<TaskItem>> GetAllAsync()
        {
            return await _context.Tasks.ToListAsync();
        }

        public async Task<TaskItem> GetByIdAsync(int id)
        {
            return await _context.Tasks.FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<TaskItem> AddAsync(TaskItem task)
        {
            _context.Tasks.Add(task);
            return task;
        }

        public async Task<TaskItem> UpdateAsync(TaskItem value)
        {
            var task = await _context.Tasks.FirstAsync(x => x.Id == value.Id);
            return value;
        }

        public async Task DeleteAsync(int id)
        {
            var TaskToDelete = await _context.Tasks.FirstAsync(d => d.Id == id);
            _context.Tasks.Remove(TaskToDelete);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
