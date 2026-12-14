using Microsoft.AspNetCore.Mvc;
using TasksManagement.core.Services;
using TasksManagement.core.Models;
using TasksManagement.core.Repositories;
using TasksManagement.PostModel;

namespace TasksManagement.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _service;

        public TaskController(ITaskService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var tasks = await _service.GetAllAsync();
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var task = await _service.GetByIdAsync(id);
            if (task == null)
                return NotFound();

            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] TaskPostModel model)
        {
            var task = new TaskItem
            {
                Name = model.Name,
                Type = model.Type,
                Description = model.Description,
                Deadline = model.Deadline,
                SubjectId = model.SubjectId
            };
            await _service.AddAsync(task);
            return Created($"api/task/{task.Id}", task);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TaskPostModel task)
        {
            var newTask = await _service.GetByIdAsync(id);
            if (newTask == null)
            {
                return NotFound();
            }
            newTask.Name = task.Name;
            newTask.SubjectId = task.SubjectId;
            newTask.Type = task.Type;
            newTask.Description = task.Description;
            newTask.Deadline = task.Deadline;
            await _service.UpdateAsync(newTask);
            return Ok(newTask);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var TaskToDelete = await _service.GetByIdAsync(id);
            if (TaskToDelete == null)
            {
                return NotFound();
            }
            await _service.DeleteAsync(TaskToDelete.Id);
            return Ok(id);
        }
    }
}
