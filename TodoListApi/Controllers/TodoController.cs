using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApi.Data;
using TodoListApi.Models;

namespace TodoListApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private readonly TodoDBContext _context;

        public TodoController(TodoDBContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> AddTodo(TodoItem todoItem)
        {
            try
            {
                _context.todoItems.Add(todoItem);
                await _context.SaveChangesAsync();
                return Ok(todoItem);
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }

        [HttpGet]
        public async Task<IActionResult> GetTodo()
        {
            try
            {
                var todoItem = await _context.todoItems.ToListAsync();
                return Ok(todoItem);
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTodobyID(int id)
        {
            try
            {
                var todoItem = await _context.todoItems.FindAsync(id);
                if (todoItem == null)
                {
                    return NotFound();
                }
                return Ok(todoItem);
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTodoby(int id, [FromBody] TodoItem todoItem)
        {
            try
            {
                if (id != todoItem.Id)
                {
                    return BadRequest("Id in To Do List is wring");
                }
                if (!await _context.todoItems.AnyAsync(p => p.Id == id))
                {
                    return NotFound();
                }

                _context.todoItems.Update(todoItem);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodo(int id)
        {
            try
            {
                var todoItem = await _context.todoItems.FindAsync(id);
                if (todoItem == null)
                {
                    return NotFound();
                }

                _context.todoItems.Remove(todoItem);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }


        }


    }
}
