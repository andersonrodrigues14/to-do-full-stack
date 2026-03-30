using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Api.Data;
using TodoApp.Api.DTOs;
using TodoApp.Api.Models;

namespace TodoApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TasksController(AppDbContext context)
        {
            _context = context;
        }

        // 🔹 Listar todas as tarefas
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var tasks = await _context.Tasks
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => new TaskDto
                {
                    Id = t.Id,
                    Description = t.Description,
                    CreatedAt = t.CreatedAt,
                    CompletedAt = t.CompletedAt
                })
                .ToListAsync();

            return Ok(tasks);
        }

        // 🔹 Listar somente pendentes
        [HttpGet("pending")]
        public async Task<IActionResult> GetPending()
        {
            var tasks = await _context.Tasks
                .Where(t => t.CompletedAt == null)
                .Select(t => new TaskDto
                {
                    Id = t.Id,
                    Description = t.Description,
                    CreatedAt = t.CreatedAt,
                    CompletedAt = t.CompletedAt
                })
                .ToListAsync();

            return Ok(tasks);
        }

        // 🔹 Listar concluídas
        [HttpGet("completed")]
        public async Task<IActionResult> GetCompleted()
        {
            var tasks = await _context.Tasks
                .Where(t => t.CompletedAt != null)
                .Select(t => new TaskDto
                {
                    Id = t.Id,
                    Description = t.Description,
                    CreatedAt = t.CreatedAt,
                    CompletedAt = t.CompletedAt
                })
                .ToListAsync();

            return Ok(tasks);
        }

        // 🔹 Criar tarefa
        [HttpPost]
        public async Task<IActionResult> Create(CreateTaskDto dto)
        {
            var task = new TaskItem
            {
                Description = dto.Description,
                CreatedAt = DateTime.Now
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = task.Id }, task);
        }

        // 🔹 Editar tarefa
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateTaskDto dto)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
                return NotFound();

            task.Description = dto.Description;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 🔹 Concluir tarefa
        [HttpPatch("{id}/complete")]
        public async Task<IActionResult> Complete(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
                return NotFound();

            task.CompletedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}