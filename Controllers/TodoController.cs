using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TodoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TodoItem>>> GetTodos()
        {
            var todos = await _context.TodoItems
                .FromSqlRaw("SELECT * FROM Todos")
                .ToListAsync();
            
            return Ok(todos);
        }

        [HttpPost]
        public async Task<ActionResult<TodoItem>> CreateTodo(TodoItem todo)
        {
            if (string.IsNullOrEmpty(todo.Task))
            {
                return BadRequest("Task is required");
            }

            var sql = "INSERT INTO Todos (Task, IsCompleted) VALUES ({0}, {1}); SELECT last_insert_rowid();";
            var id = await _context.Database.ExecuteSqlRawAsync(sql, todo.Task, todo.IsCompleted ? 1 : 0);
            
            todo.Id = id;
            
            return CreatedAtAction(nameof(GetTodos), new { id = todo.Id }, todo);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTodo(int id, TodoItem todo)
        {
            if (string.IsNullOrEmpty(todo.Task))
            {
                return BadRequest("Task is required");
            }

            var sql = "UPDATE Todos SET Task = {0}, IsCompleted = {1} WHERE Id = {2}";
            await _context.Database.ExecuteSqlRawAsync(sql, todo.Task, todo.IsCompleted ? 1 : 0, id);
            
            return NoContent();
        }
    }
}
