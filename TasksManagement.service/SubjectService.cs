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
    public class SubjectService : ISubjectService
    {
        private readonly ISubjectRepository _subjectRepository;

        public SubjectService(ISubjectRepository subjectRepository)
        {
            _subjectRepository = subjectRepository;
        }

        public async Task<List<Subject>> GetAllAsync()
        {
            return await _subjectRepository.GetAllAsync();
        }

        public async Task<Subject> GetByIdAsync(int id)
        {
            return await _subjectRepository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(Subject sub)
        {
            await _subjectRepository.UpdateAsync(sub);
            await _subjectRepository.SaveAsync();
        }

        public async Task AddAsync(Subject sub)
        {
            await _subjectRepository.AddAsync(sub);
            await _subjectRepository.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _subjectRepository.DeleteAsync(id);
            await _subjectRepository.SaveAsync();
        }
    }
}
