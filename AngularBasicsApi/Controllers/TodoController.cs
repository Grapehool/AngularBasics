using Microsoft.AspNetCore.Mvc;
using AngularBasicsApi.Models;

namespace AngularBasicsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private static List<TodoItem> items = new()
        {
            new TodoItem { Id = 1, Title = "Learn Angular" },
            new TodoItem { Id = 2, Title = "Build CRUD App" }
        };

        [HttpGet]
        public ActionResult<IEnumerable<TodoItem>> Get()
        {
            return Ok(items);
        }

        [HttpPost]
        public ActionResult Post(TodoItem item)
        {
            item.Id = items.Count + 1;
            items.Add(item);

            return Ok(item);
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, TodoItem updatedItem)
        {
            var item = items.FirstOrDefault(x => x.Id == id);

            if (item == null)
                return NotFound();

            item.Title = updatedItem.Title;

            return Ok(item);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var item = items.FirstOrDefault(x => x.Id == id);

            if (item == null)
                return NotFound();

            items.Remove(item);

            return Ok();
        }

        [HttpGet("{id}")]
        public ActionResult<TodoItem> GetById(int id)
        {
            var item = items.FirstOrDefault(x => x.Id == id);

            if (item == null)
                return NotFound();

            return Ok(item);
        }
    }
}