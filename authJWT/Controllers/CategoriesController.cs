using authJWT.Connection;
using authJWT.Interfaces;
using authJWT.Models;
using authJWT.Requests;
using authJWT.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace authJWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Service.Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _service;
        private readonly ContextDb _context;

        public CategoriesController(ICategoryService service, ContextDb context)
        {
            _service = service;
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult> GetCategories()
        {
            return await _service.GetCategories();
        }

        [HttpPost("get")]
        public async Task<ActionResult> GetCategory([FromBody] GetCategoryRequest request)
        {
            var category = await _context.Categories
                .Include(c => c.Items.Where(i => i.IsActive))
                .FirstOrDefaultAsync(c => c.Id == request.Id);

            if (category == null)
                return NotFound(new { message = "Категория не найдена" });

            return Ok(new
            {
                category.Id,
                category.Name,
                Items = category.Items.Select(i => new
                {
                    i.Id,
                    i.Name,
                    i.Price,
                    i.Count
                })
            });
        }

        [HttpPost]
        [AuthorizeRole("Администратор")]
        public async Task<ActionResult> CreateCategory([FromBody] CreateCategoryRequest request)
        {
            return await _service.CreateCategory(request.Name);
        }

        [HttpPut]
        [AuthorizeRole("Администратор")]
        public async Task<IActionResult> UpdateCategory([FromBody] UpdateCategoryRequest request)
        {
            var category = await _context.Categories.FindAsync(request.Id);
            if (category == null)
                return NotFound(new { message = "Категория не найдена" });

            category.Name = request.Name;
            await _context.SaveChangesAsync();
             
            return NoContent();
        }

        [HttpDelete]
        [AuthorizeRole("Администратор")]
        public async Task<ActionResult> DeleteCategory([FromBody] DeleteCategoryRequest request)
        {
            return await _service.DeleteCategory(request.Id);
        }
    }
}

