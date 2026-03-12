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
    public class PeminjamanController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PeminjamanController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Authorize(Roles = "petugas,admin")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var peminjaman = await _context.Peminjaman
                    .Include(p => p.Anggota)
                    .Include(p => p.Buku)
                    .Include(p => p.User)
                    .ToListAsync();
                return Ok(new
                {
                    message = "success",
                    data = peminjaman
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
        [Authorize(Roles = "petugas")]
        public async Task<IActionResult> Create(PeminjamanDto dto)
        {
            try
            {
                var buku = await _context.Buku.FindAsync(dto.BukuId);

                if (buku == null)
                {
                    return NotFound(new
                    {
                        message = "Buku tidak ditemukan"
                    });
                }

                if (buku.Stok <= 0)
                {
                    return BadRequest(new
                    {
                        message = "Stok buku habis"
                    });
                }

                buku.Stok -= 1;

                var peminjaman = new Peminjaman
                {
                    AnggotaId = dto.AnggotaId,
                    UserId = dto.UserId,
                    BukuId = dto.BukuId,
                    TanggalPinjam = dto.TanggalPinjam,
                    TanggalJatuhTempo = dto.TanggalJatuhTempo,
                    Status = "Dipinjam"
                };
                _context.Peminjaman.Add(peminjaman);
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    message = "success",
                    data = peminjaman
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
