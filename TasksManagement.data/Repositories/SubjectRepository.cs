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
    public class SubjectRepository : ISubjectRepository
    {
        private readonly DataContext _context;
        public SubjectRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<List<Subject>> GetAllAsync()
        {
            return await _context.Subjects.ToListAsync();
        }

        public async Task<Subject> GetByIdAsync(int id)
        {
            return await _context.Subjects.FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Subject> AddAsync(Subject value)
        {
            _context.Subjects.Add(value);
            return value;
        }
        public async Task<Subject> UpdateAsync(Subject value)
        {
            var sub = await _context.Subjects.FirstAsync(x => x.Id == value.Id);
            _context.Subjects.Update(sub);
            return sub;
        }

        public async Task DeleteAsync(int id)
        {
            var SubjectToDelete = await _context.Subjects.FirstAsync(d => d.Id == id);
            _context.Subjects.Remove(SubjectToDelete);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
