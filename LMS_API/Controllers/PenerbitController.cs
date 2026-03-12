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
    public class PenerbitController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PenerbitController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var penerbits = await _context.Penerbit.ToListAsync();
                return Ok(new
                {
                    message = "success",
                    data = penerbits
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "error",
                    data = new List<object>()
                });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(PenerbitDto dto)
        {
            try
            {
                var penerbit = new Penerbit
                {
                    Nama = dto.Nama,
                    Alamat = dto.Alamat,
                    Telepon = dto.Telepon,
                };
                _context.Penerbit.Add(penerbit);
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    message = "success",
                    data = penerbit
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
        public async Task<IActionResult> Update(int id, PenerbitDto dto)
        {
            try
            {
                var penerbit = await _context.Penerbit.FindAsync(id);
                if (penerbit == null)
                {
                    return StatusCode(400, new
                    {
                        message = "tidak ditemukan",
                        data = new List<object>()
                    });
                }
                penerbit.Nama = dto.Nama;
                penerbit.Alamat = dto.Alamat;
                penerbit.Telepon = dto.Telepon;
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    message = "success",
                    data = penerbit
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
                var penerbit = await _context.Penerbit.FindAsync(id);
                if (penerbit == null)
                {
                    return StatusCode(400, new
                    {
                        message = "tidak ditemukan",
                        data = new List<object>()
                    });
                }
                _context.Penerbit.Remove(penerbit);
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    message = "success",
                    data = penerbit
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
