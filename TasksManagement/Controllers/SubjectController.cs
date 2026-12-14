using Microsoft.AspNetCore.Mvc;
using TasksManagement.core.Models;
using TasksManagement.core.Services;

namespace TasksManagement.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly ISubjectService _service;

        public SubjectController(ISubjectService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var subjects = await _service.GetAllAsync();
            return Ok(subjects);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var subject = await _service.GetByIdAsync(id);
            if (subject == null)
                return NotFound();

            return Ok(subject);
        }

        [HttpPost]
        public async Task<IActionResult> Add(Subject subject)
        {
            await _service.AddAsync(subject);
            return Created($"api/subject/{subject.Id}", subject);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Subject subject)
        {
            var sub = await _service.GetByIdAsync(id);
            if (sub == null)
            {
                return NotFound();
            }
            sub.SubjectName = subject.SubjectName;
            sub.Day = subject.Day;
            await _service.UpdateAsync(sub);
            return Ok(sub);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var subjectToDelete = await _service.GetByIdAsync(id);
            if (subjectToDelete == null)
            {
                return NotFound();
            }

            await _service.DeleteAsync(subjectToDelete.Id);
            return Ok(id);
        }
    }
}
