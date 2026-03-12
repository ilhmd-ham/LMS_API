using LMS_API.Data;
using LMS_API.Dto;
using LMS_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "admin")]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var users = await _context.Users.Include(u => u.Role).ToListAsync();

                return Ok(new
                {
                    message = "success",
                    data = users
                });
            }
            catch(Exception)
            {
                return StatusCode(500, new
                {
                    message = "error",
                    data = new List<object>()
                });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(UserDto dto)
        {
            try
            {
                var user = new User
                {
                    Username = dto.Username,
                    Password = dto.Password,
                    RoleId = 2
                };
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    message = "success",
                    data = user
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "error",
                    data = new List<object>()
                });
            }
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, UserDto dto)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    return StatusCode(400, new
                    {
                        message = "tidak ditemukan",
                        data = new List<object>()
                    });
                }
                user.Username = dto.Username;
                user.Password = dto.Password;
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    message = "success",
                    data = user
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "error",
                    data = new List<object>()
                });
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    return StatusCode(400, new
                    {
                        message = "tidak ditemukan",
                        data = new List<object>()
                    });
                }
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    message = "success",
                    data = user
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "error",
                    data = new List<object>()
                });
            }
        }
    }
}
