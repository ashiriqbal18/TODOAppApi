using Microsoft.AspNetCore.Mvc;
using ToDoApi.Models;
using ToDoApi.Repositories;

namespace ToDoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITasksRepository _tasksRepository;

        public TasksController(ITasksRepository tasksRepository)
        {
            _tasksRepository = tasksRepository;
        }

        // GET: api/tasks/{userId}  -> Get all tasks for a user
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetAll(int userId)
        {
            var tasks = await _tasksRepository.GetAllAsync(userId);
            return Ok(tasks);
        }

        // GET: api/tasks/task/5 -> Get single task by Id
        [HttpGet("task/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var task = await _tasksRepository.GetByIdAsync(id);
            if (task == null)
                return NotFound(new { Message = "Task not found" });

            return Ok(task);
        }

        // POST: api/tasks -> Add a new task
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Tasks task)
        {
            if (task == null || string.IsNullOrWhiteSpace(task.Text))
                return BadRequest(new { Message = "Task text is required" });

            int newId = await _tasksRepository.AddAsync(task);
            return Ok(new { Message = "Task added", TaskId = newId });
        }

        // PUT: api/tasks/{id} -> Update a task
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Tasks task)
        {
            if (task == null || string.IsNullOrWhiteSpace(task.Text))
                return BadRequest(new { Message = "Task text is required" });

            task.Id = id;
            bool updated = await _tasksRepository.UpdateAsync(task);
            if (!updated)
                return NotFound(new { Message = "Task not found" });

            return Ok(new { Message = "Task updated" });
        }

        // DELETE: api/tasks/{id} -> Delete a task
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _tasksRepository.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { Message = "Task not found" });

            return Ok(new { Message = "Task deleted" });
        }
    }
}
