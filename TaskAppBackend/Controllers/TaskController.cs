using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using TaskAppBackend.Data;
using TaskAppBackend.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TaskAppBackend.Controllers
{
    [ApiController]
    [Route("api/tasks")]
    public class TaskController : ControllerBase
    {
        private readonly DatabaseContext _context;
        public TaskController(DatabaseContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetTasks([FromQuery] int userId, [FromQuery] DateOnly selectedDate)
        {
            var tasks = _context.Tasks.Where(t => t.UserId == userId && t.Date == selectedDate).ToList();
            return Ok(tasks);
        }

        [HttpPost]
        public IActionResult CreateTask([FromBody] TaskRequest taskData)
        {
            if (taskData == null)
                return BadRequest(new { success = false, message = "Данные задачи отсутствуют" });
            
            var user = _context.Users.SingleOrDefault(u => u.UserId == taskData.UserId);
            var newTask = new Models.Task { UserId = taskData.UserId, Title = taskData.Title, Description = taskData.Description, Date = taskData.Date, Priority = taskData.Priority, Status = taskData.Status, Theme = taskData.Theme, User = user };
            _context.Tasks.Add(newTask);
            _context.SaveChanges();
            return Ok(new { success = true, task = newTask });
        }

        [HttpPut("{id}")]
        public IActionResult UpdateTask(int id, [FromBody] TaskRequest updatedTask)
        {
            var task = _context.Tasks.FirstOrDefault(t => t.TaskId == updatedTask.TaskId);
            if (task == null)
                return NotFound(new { success = false, message = "Задача не найдена" });

            var user = _context.Users.SingleOrDefault(u => u.UserId == updatedTask.UserId);

            task.TaskId = updatedTask.TaskId;
            task.UserId = updatedTask.UserId;
            task.Title = updatedTask.Title;
            task.Description = updatedTask.Description;
            task.Status = updatedTask.Status;
            task.Priority = updatedTask.Priority;
            task.Theme = updatedTask.Theme;
            task.Date = updatedTask.Date;
            task.User = user;

            _context.SaveChanges();
            return Ok(new { success = true, task });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteTask(int id)
        {
            var task = _context.Tasks.FirstOrDefault(t => t.TaskId == id);
            if (task == null)
                return NotFound(new { success = false, message = "Задача не найдена." });

            _context.Tasks.Remove(task);
            _context.SaveChanges();
            return Ok(new { success = true });
        }

    }

    public class TaskRequest
    {
        public int TaskId { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; }
        public string Priority { get; set; }
        public string Theme { get; set; }
        public DateOnly Date { get; set; }
    }

}
