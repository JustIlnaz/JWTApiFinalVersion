using authJWT.Interfaces;
using authJWT.Requests;
using authJWT.Service;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace authJWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Service.Authorize]
    public class ItemsController : ControllerBase
    {
        private readonly IItemService _service;

        public ItemsController(IItemService service)
        {
            _service = service;
        }

        [HttpPost("get")]
        public async Task<ActionResult> GetItems([FromBody] GetItemsRequest request)
        {   
            return await _service.GetItems(request.CategoryId, request.MinPrice, request.MaxPrice, request.InStock, request.SortBy, request.SortOrder);
        }

        [HttpPost("get-by-id")]
        public async Task<ActionResult> GetItem([FromBody] GetItemRequest request)
        {
            return await _service.GetItem(request.Id);
        }

        [HttpPost]
        [AuthorizeRole("Администратор", "Менеджер")]
        public async Task<ActionResult> CreateItem([FromBody] CreateItem request)
        {
            return await _service.CreateItem(request);
        }

        [HttpPut]
        [AuthorizeRole("Администратор", "Менеджер")]
        public async Task<ActionResult> UpdateItem([FromBody] UpdateItemRequest request)
        {
            return await _service.UpdateItem(request.Id, request.Item);
        }

        [HttpDelete]
        [AuthorizeRole("Администратор", "Менеджер")]
        public async Task<ActionResult> DeleteItem([FromBody] DeleteItemRequest request)
        {
            return await _service.DeleteItem(request.Id);
        }
    }
}

