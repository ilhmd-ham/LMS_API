using LMS_API.Data;
using LMS_API.Dto;
using LMS_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS_API.Controllers
{
    [ApiController]
    [Authorize(Roles = "admin")]
    [Route("api/[controller]")]
    public class KategoriController : ControllerBase
    {
        private readonly AppDbContext _context;

        public KategoriController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var kategoris = await _context.Kategori.ToListAsync();
                return Ok(new
                {
                    message = "success",
                    data = kategoris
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

        [HttpPost("create")]
        public async Task<IActionResult> Create(KategoriDto dto)
        {
            try
            {
                var kategori = new Kategori
                {
                    Nama = dto.Nama,
                };
                _context.Kategori.Add(kategori);
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    message = "success",
                    data = kategori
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
        public async Task<IActionResult> Update(int id, KategoriDto dto)
        {
            try
            {
                var kategori = await _context.Kategori.FindAsync(id);
                if (kategori == null)
                {
                    return StatusCode(400, new
                    {
                        message = "tidak ditemukan",
                        data = new List<object>()
                    });
                }
                kategori.Nama = dto.Nama;
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    message = "success",
                    data = kategori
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
                var kategori = await _context.Kategori.FindAsync(id);
                if (kategori == null)
                {
                    return StatusCode(400, new
                    {
                        message = "tidak ditemukan",
                        data = new List<object>()
                    });
                }
                _context.Kategori.Remove(kategori);
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    message = "success",
                    data = kategori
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
