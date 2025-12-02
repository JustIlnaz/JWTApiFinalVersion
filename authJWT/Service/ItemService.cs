using authJWT.Connection;
using authJWT.Interfaces;
using authJWT.Models;
using authJWT.Requests;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace authJWT.Service
{
    public class ItemService : IItemService
    {
        private readonly ContextDb _context;

        public ItemService(ContextDb context)
        {
            _context = context;
        }

        public async Task<ActionResult> GetItems(int? categoryId, decimal? minPrice, decimal? maxPrice, bool? inStock, string? sortBy, string? sortOrder)
        {
            var itemsList = await _context.Items
                .Include(i => i.Category)
                .Where(i => i.IsActive)
                .Where(i => !categoryId.HasValue || i.CategoryId == categoryId.Value)
                .Where(i => !minPrice.HasValue || i.Price >= minPrice.Value)
                .Where(i => !maxPrice.HasValue || i.Price <= maxPrice.Value)
                .Where(i => !inStock.HasValue || !inStock.Value || i.Count > 0)
                .Select(i => new
                {
                    i.Id,
                    i.Name,
                    i.Description,
                    i.Price,
                    i.Count,
                    i.IsActive,
                    i.CreatedAt,
                    CategoryName = i.Category.Name,
                    CategoryId = i.CategoryId
                })
                .ToListAsync();

            var items = sortBy?.ToLower() switch
            {
                "price" when sortOrder == "desc" => itemsList.OrderByDescending(i => i.Price),
                "price" => itemsList.OrderBy(i => i.Price),
                "date" when sortOrder == "desc" => itemsList.OrderByDescending(i => i.CreatedAt),
                "date" => itemsList.OrderBy(i => i.CreatedAt),
                _ => itemsList.OrderBy(i => i.Name)
            };

            return new OkObjectResult(items);
        }

        public async Task<ActionResult> GetItem(int id)
        {
            var item = await _context.Items
                .Include(i => i.Category)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (item == null)
                return new NotFoundObjectResult(new { message = "Товар не найден" });

            return new OkObjectResult(new
            {
                item.Id,
                item.Name,
                item.Description,
                item.Price,
                item.Count,
                item.IsActive,
                item.CreatedAt,
                CategoryName = item.Category.Name,
                CategoryId = item.CategoryId
            });
        }

        public async Task<ActionResult> CreateItem(CreateItem request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                return new BadRequestObjectResult(new { message = "Название товара не может быть пустым" });

            if (request.Name.Length > 200)
                return new BadRequestObjectResult(new { message = "Название товара не может превышать 200 символов" });

            if (request.Price < 0)
                return new BadRequestObjectResult(new { message = "Цена не может быть отрицательной" });

            if (request.Count < 0)
                return new BadRequestObjectResult(new { message = "Количество не может быть отрицательным" });

            if (request.CategoryId <= 0)
                return new BadRequestObjectResult(new { message = "Неверный ID категории" });

            var category = await _context.Categories.FindAsync(request.CategoryId);
            if (category == null)
                return new NotFoundObjectResult(new { message = "Категория не найдена" });

            var item = new Item
            {
                Name = request.Name,
                Description = request.Description ?? string.Empty,
                Price = request.Price,
                Count = request.Count,
                CategoryId = category.Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Items.Add(item);
            await _context.SaveChangesAsync();

            var response = new
            {
                item.Id,
                item.Name,
                item.Description,
                item.Price,
                item.Count,
                item.IsActive,
                item.CreatedAt,
                CategoryName = category.Name,
                CategoryId = item.CategoryId
            };

            return new CreatedAtActionResult("GetItems", "Items", new { id = item.Id }, response);
        }

        public async Task<ActionResult> UpdateItem(int id, CreateItem request)
        {
            if (id <= 0)
                return new BadRequestObjectResult(new { message = "Неверный ID товара" });

            var item = await _context.Items.FindAsync(id);
            if (item == null)
                return new NotFoundObjectResult(new { message = "Товар не найден" });

            if (string.IsNullOrWhiteSpace(request.Name))
                return new BadRequestObjectResult(new { message = "Название товара не может быть пустым" });

            if (request.Price < 0)
                return new BadRequestObjectResult(new { message = "Цена не может быть отрицательной" });

            if (request.Count < 0)
                return new BadRequestObjectResult(new { message = "Количество не может быть отрицательным" });

            if (request.CategoryId <= 0)
                return new BadRequestObjectResult(new { message = "Неверный ID категории" });

            var category = await _context.Categories.FindAsync(request.CategoryId);
            if (category == null)
                return new NotFoundObjectResult(new { message = "Категория не найдена" });

            item.Name = request.Name;
            item.Description = request.Description;
            item.Price = request.Price;
            item.Count = request.Count;
            item.CategoryId = category.Id;

            await _context.SaveChangesAsync();

            return new NoContentResult();
        }

        public async Task<ActionResult> DeleteItem(int id)
        {
            if (id <= 0)
                return new BadRequestObjectResult(new { message = "Неверный ID товара" });

            var item = await _context.Items.FindAsync(id);
            if (item == null)
                return new NotFoundObjectResult(new { message = "Товар не найден" });

            item.IsActive = false;
            await _context.SaveChangesAsync();

            return new NoContentResult();
        }
    }
}

