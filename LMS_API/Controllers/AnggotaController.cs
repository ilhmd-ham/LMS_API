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
    public class AnggotaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AnggotaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var anggota = await _context.Anggota.ToListAsync();
                return Ok(new
                {
                    message = "success",
                    data = anggota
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
        public async Task<IActionResult> Create(AnggotaDto dto)
        {
            try
            {
                var anggota = new Anggota
                {
                    KodeAnggota = dto.KodeAnggota,
                    Nama = dto.Nama,
                    Alamat = dto.Alamat,
                    Telepon = dto.Telepon,
                    Email = dto.Email,
                };
                _context.Anggota.Add(anggota);
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    message = "success",
                    data = anggota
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
        public async Task<IActionResult> Update(int id, AnggotaDto dto)
        {
            try
            {
                var anggota = await _context.Anggota.FindAsync(id);
                if (anggota == null)
                {
                    return StatusCode(400, new
                    {
                        message = "tidak ditemukan",
                        data = new List<object>()
                    });
                }
                anggota.KodeAnggota = dto.KodeAnggota;
                anggota.Nama = dto.Nama;
                anggota.Alamat = dto.Alamat;
                anggota.Telepon = dto.Telepon;
                anggota.Email = dto.Email;
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    message = "success",
                    data = anggota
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
                var anggota = await _context.Anggota.FindAsync(id);
                if (anggota == null)
                {
                    return StatusCode(400, new
                    {
                        message = "tidak ditemukan",
                        data = new List<object>()
                    });
                }
                _context.Anggota.Remove(anggota);
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    message = "success",
                    data = anggota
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
