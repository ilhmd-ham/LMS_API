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
    public class BukuController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BukuController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var buku = await _context.Buku.Include(b => b.Kategori).Include(b => b.Penerbit).ToListAsync();
                return Ok(new
                {
                    message = "success",
                    data = buku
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
        public async Task<IActionResult> Create(BukuDto dto)
        {
            try
            {
                var buku = new Buku
                {
                    Isbn = dto.Isbn,
                    Judul = dto.Judul,
                    Pengarang = dto.Pengarang,
                    TahunTerbit = dto.TahunTerbit,
                    KategoriId = dto.KategoriId,
                    PenerbitId = dto.PenerbitId,
                    Stok = dto.Stok,
                    LokasiRak = dto.LokasiRak,
                };
                _context.Buku.Add(buku);
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    message = "success",
                    data = buku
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
        public async Task<IActionResult> Update(int id, BukuDto dto)
        {
            try
            {
                var buku = await _context.Buku.FindAsync(id);
                if (buku == null)
                {
                    return StatusCode(400, new
                    {
                        message = "tidak ditemukan",
                        data = new List<object>()
                    });
                }
                buku.Isbn = dto.Isbn;
                buku.Judul = dto.Judul;
                buku.Pengarang = dto.Pengarang;
                buku.TahunTerbit = dto?.TahunTerbit;
                buku.KategoriId = dto?.KategoriId;
                buku.PenerbitId = dto?.PenerbitId;
                buku.Stok = dto?.Stok;
                buku.LokasiRak = dto?.LokasiRak;
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    message = "success",
                    data = buku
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
                var buku = await _context.Buku.FindAsync(id);
                if (buku == null)
                {
                    return StatusCode(400, new
                    {
                        message = "tidak ditemukan",
                        data = new List<object>()
                    });
                }
                _context.Buku.Remove(buku);
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    message = "success",
                    data = buku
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
    }
}
