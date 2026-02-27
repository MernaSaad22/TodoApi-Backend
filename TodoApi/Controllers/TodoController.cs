//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using TodoApi.Models;
//using TodoApi.DTOs.Request;   
//using TodoApi.DTOs.Response;
//using TodoApi.Moldels;
//using Microsoft.AspNetCore.Authorization;

//namespace TodoApi.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    [Authorize]
//    public class TodoController : ControllerBase
//    {
//        private readonly TodoContext _context;

//        public TodoController(TodoContext context)
//        {
//            _context = context;
//        }


//        [HttpGet]
//        public async Task<ActionResult<IEnumerable<TodoItemResponse>>> GetTodos()
//        {

//            var todos = await _context.TodoItems
//                .Select(t => new TodoItemResponse
//                {
//                    Id = t.Id,
//                    Title = t.Title,
//                    IsCompleted = t.IsCompleted
//                })
//                .ToListAsync();

//            return Ok(todos);
//        }


//        [HttpGet("{id}")]
//        public async Task<ActionResult<TodoItemResponse>> GetTodo(int id)
//        {
//            var todoItem = await _context.TodoItems.FindAsync(id);

//            if (todoItem == null) return NotFound();


//            var response = new TodoItemResponse
//            {
//                Id = todoItem.Id,
//                Title = todoItem.Title,
//                IsCompleted = todoItem.IsCompleted
//            };

//            return Ok(response);
//        }


//        [HttpPost]
//        public async Task<ActionResult<TodoItemResponse>> PostTodo(TodoItemRequest requestDTO)
//        {

//            var todoItem = new TodoItem
//            {
//                Title = requestDTO.Title,
//                IsCompleted = requestDTO.IsCompleted
//            };

//            _context.TodoItems.Add(todoItem);
//            await _context.SaveChangesAsync();


//            var responseDTO = new TodoItemResponse
//            {
//                Id = todoItem.Id,
//                Title = todoItem.Title,
//                IsCompleted = todoItem.IsCompleted
//            };

//            return CreatedAtAction(nameof(GetTodo), new { id = responseDTO.Id }, responseDTO);
//        }


//        [HttpPut("{id}")]
//        public async Task<IActionResult> PutTodo(int id, TodoItemRequest requestDTO)
//        {
//            var todoItem = await _context.TodoItems.FindAsync(id);
//            if (todoItem == null) return NotFound();


//            todoItem.Title = requestDTO.Title;
//            todoItem.IsCompleted = requestDTO.IsCompleted;

//            await _context.SaveChangesAsync();

//            return NoContent();
//        }


//        [HttpDelete("{id}")]
//        public async Task<IActionResult> DeleteTodo(int id)
//        {
//            var todoItem = await _context.TodoItems.FindAsync(id);
//            if (todoItem == null) return NotFound();

//            _context.TodoItems.Remove(todoItem);
//            await _context.SaveChangesAsync();

//            return NoContent();
//        }
//    }
//}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Models;
using TodoApi.DTOs.Request;
using TodoApi.DTOs.Response;
using TodoApi.Moldels; // تأكدي إن السبيلنج كدة عندك فعلاً
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims; // ضروري عشان نقدر نقرأ الـ Claims

namespace TodoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // ممنوع الدخول بدون توكن
    public class TodoController : ControllerBase
    {
        private readonly TodoContext _context;

        public TodoController(TodoContext context)
        {
            _context = context;
        }

        // دالة مساعدة عشان نجيب الـ ID بتاع اليوزر الحالي من التوكن
        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TodoItemResponse>>> GetTodos()
        {
            var userId = GetUserId(); // عرفنا مين اللي بيكلمنا

            var todos = await _context.TodoItems
                .Where(t => t.UserId == userId) // فلترة: هات حاجته هو بس
                .Select(t => new TodoItemResponse
                {
                    Id = t.Id,
                    Title = t.Title,
                    IsCompleted = t.IsCompleted
                })
                .ToListAsync();

            return Ok(todos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TodoItemResponse>> GetTodo(int id)
        {
            var userId = GetUserId();
            // لازم نتأكد إن التاسك دي ملك اليوزر ده
            var todoItem = await _context.TodoItems
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (todoItem == null) return NotFound("المهمة غير موجودة أو لا تملك صلاحية الوصول إليها");

            var response = new TodoItemResponse
            {
                Id = todoItem.Id,
                Title = todoItem.Title,
                IsCompleted = todoItem.IsCompleted
            };

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<TodoItemResponse>> PostTodo(TodoItemRequest requestDTO)
        {
            var userId = GetUserId();

            var todoItem = new TodoItem
            {
                Title = requestDTO.Title,
                IsCompleted = requestDTO.IsCompleted,
                UserId = userId // بنربط المهمة باليوزر اللي كريتها
            };

            _context.TodoItems.Add(todoItem);
            await _context.SaveChangesAsync();

            var responseDTO = new TodoItemResponse
            {
                Id = todoItem.Id,
                Title = todoItem.Title,
                IsCompleted = todoItem.IsCompleted
            };

            return CreatedAtAction(nameof(GetTodo), new { id = responseDTO.Id }, responseDTO);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTodo(int id, TodoItemRequest requestDTO)
        {
            var userId = GetUserId();
            var todoItem = await _context.TodoItems
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (todoItem == null) return NotFound();

            todoItem.Title = requestDTO.Title;
            todoItem.IsCompleted = requestDTO.IsCompleted;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodo(int id)
        {
            var userId = GetUserId();
            var todoItem = await _context.TodoItems
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (todoItem == null) return NotFound();

            _context.TodoItems.Remove(todoItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}