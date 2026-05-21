using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AngularBasicsApi.Models;
using AngularBasicsApi.Data;

namespace AngularBasicsApi.Controllers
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
        public async Task<ActionResult<IEnumerable<TodoItem>>> Get()
        {
            return Ok(await _context.TodoItems.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TodoItem>> GetById(int id)
        {
            var item = await _context.TodoItems.FindAsync(id);

            if (item == null)
                return NotFound();

            return Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult> Post(TodoItem item)
        {
            _context.TodoItems.Add(item);

            await _context.SaveChangesAsync();

            return Ok(item);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, TodoItem updatedItem)
        {
            var item = await _context.TodoItems.FindAsync(id);

            if (item == null)
                return NotFound();

            item.Title = updatedItem.Title;

            await _context.SaveChangesAsync();

            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var item = await _context.TodoItems.FindAsync(id);

            if (item == null)
                return NotFound();

            _context.TodoItems.Remove(item);

            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}