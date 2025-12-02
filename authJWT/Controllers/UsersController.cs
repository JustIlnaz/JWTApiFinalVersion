using authJWT.Connection;
using authJWT.Interfaces;
using authJWT.Models;
using authJWT.Requests;
using authJWT.Service;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace authJWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Service.Authorize]
    public class UsersController : ControllerBase
    {
        private readonly ContextDb _context;
        private readonly IUserService _userService;
        private readonly PasswordHasher<User> _passwordHasher;

        public UsersController(ContextDb context, IUserService userService)
        {
            _context = context;
            _userService = userService;
            _passwordHasher = new PasswordHasher<User>();
        }

        private string GetUserRole()
        {
            return User.FindFirst(ClaimTypes.Role)?.Value ?? "";
        }

        // POST: api/Users/get - Просмотр пользователей (Админ, Менеджер)
        [HttpPost("get")]
        [AuthorizeRole("Администратор", "Менеджер")]
        public async Task<ActionResult> GetUsers([FromBody] GetUsersRequest request)
        {
            IQueryable<User> query = _context.Users.Include(u => u.Role);

            var userRole = GetUserRole();
            if (userRole == "Менеджер")
            {
                // Менеджер видит только покупателей
                query = query.Where(u => u.Role.NameRole == "Покупатель");
            }

            if (!string.IsNullOrEmpty(request.Role))
            {
                query = query.Where(u => u.Role.NameRole == request.Role);
            }

            var users = await query.Select(u => new
            {
                u.Id,
                u.Email,
                u.FullName,
                u.Phone,
                u.CreatedAt,
                Role = u.Role.NameRole
            }).ToListAsync();

            return Ok(users);
        }

        // POST: api/Users/get-by-id
        [HttpPost("get-by-id")]
        [AuthorizeRole("Администратор", "Менеджер")]
        public async Task<ActionResult> GetUser([FromBody] GetUserRequest request)
        {
            var userRole = GetUserRole();
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == request.Id);

            if (user == null)
                return NotFound(new { message = "Пользователь не найден" });

            if (userRole == "Менеджер" && user.Role.NameRole != "Покупатель")
                return Forbid();

            return Ok(new
            {
                user.Id,
                user.Email,
                user.FullName,
                user.Phone,
                user.AdressDelivery,
                user.CreatedAt,
                user.UpdatedAt,
                Role = user.Role.NameRole
            });
        }

        // POST: api/Users/employees - Создание сотрудника (Админ)
        [HttpPost("employees")]
        [AuthorizeRole("Администратор")]
        public async Task<ActionResult> CreateEmployee([FromBody] CreateEmployeeRequest request)
        {
            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
                return BadRequest(new { message = "Пользователь с таким email уже существует" });

            var role = await _context.Roles.FirstOrDefaultAsync(r => r.NameRole == request.Role);
            if (role == null)
                return NotFound(new { message = "Роль не найдена" });

            var user = new User
            {
                Email = request.Email,
                FullName = request.FullName,
                Phone = request.Phone,
                RoleId = role.IdRole,
                CreatedAt = DateTime.UtcNow
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, new
            {
                user.Id,
                user.Email,
                user.FullName,
                Role = role.NameRole
            });
        }

        // PUT: api/Users/role - Изменение роли пользователя (Админ)
        [HttpPut("role")]
        [AuthorizeRole("Администратор")]
        public async Task<ActionResult> EditRole([FromBody] EditRoleRequest request)
        {
            return await _userService.EditRole(request.Id, request.RoleId);
        }

        // PUT: api/Users - Обновление пользователя (Админ, Менеджер)
        [HttpPut]
        [AuthorizeRole("Администратор", "Менеджер")]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserByIdRequest request)
        {
            var userRole = GetUserRole();
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == request.Id);

            if (user == null)
                return NotFound(new { message = "Пользователь не найден" });

            if (userRole == "Менеджер" && user.Role.NameRole != "Покупатель")
                return Forbid();

            if (!string.IsNullOrEmpty(request.User.Email) && request.User.Email != user.Email)
            {
                if (await _context.Users.AnyAsync(u => u.Email == request.User.Email))
                    return BadRequest(new { message = "Пользователь с таким email уже существует" });
                user.Email = request.User.Email;
            }

            if (!string.IsNullOrEmpty(request.User.FullName))
                user.FullName = request.User.FullName;

            if (!string.IsNullOrEmpty(request.User.Phone))
                user.Phone = request.User.Phone;

            if (!string.IsNullOrEmpty(request.User.AdressDelivery))
                user.AdressDelivery = request.User.AdressDelivery;

            if (userRole == "Администратор" && !string.IsNullOrEmpty(request.User.Role))
            {
                var role = await _context.Roles.FirstOrDefaultAsync(r => r.NameRole == request.User.Role);
                if (role != null)
                    user.RoleId = role.IdRole;
            }

            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Users - Удаление пользователя (Админ)
        [HttpDelete]
        [AuthorizeRole("Администратор")]
        public async Task<IActionResult> DeleteUser([FromBody] DeleteUserRequest request)
        {
            var user = await _context.Users.FindAsync(request.Id);
            if (user == null)
                return NotFound(new { message = "Пользователь не найден" });

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

    public class CreateEmployeeRequest
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Role { get; set; } = "Менеджер";
    }

    public class UpdateUserRequest
    {
        public string? Email { get; set; }
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string? AdressDelivery { get; set; }
        public string? Role { get; set; }
    }
}




