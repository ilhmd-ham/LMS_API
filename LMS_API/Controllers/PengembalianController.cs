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
    public class PengembalianController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PengembalianController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Authorize(Roles = "petugas,admin")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var pengembalian = await _context.Pengembalian.Include(p => p.Peminjaman).ToListAsync();
                return Ok(new
                {
                    message = "success",
                    data = pengembalian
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
        public async Task<IActionResult> Create(PengembalianDto dto)
        {
            try
            {
                var peminjaman = await _context.Peminjaman.FindAsync(dto.PeminjamanId);

                if (peminjaman == null)
                {
                    return NotFound(new
                    {
                        message = "Data peminjaman tidak ditemukan"
                    });
                }

                decimal denda = 0;
                if (dto.TanggalKembali > peminjaman.TanggalJatuhTempo)
                {
                    var telatHari = (dto.TanggalKembali - peminjaman.TanggalJatuhTempo).Days;
                    denda = telatHari * 2000;
                }

                var pengembalian = new Pengembalian
                {
                    PeminjamanId = dto.PeminjamanId,
                    TanggalKembali = dto.TanggalKembali,
                    TotalDenda = denda
                };

                _context.Pengembalian.Add(pengembalian);

                peminjaman.Status = "Selesai";

                var buku = await _context.Buku.FindAsync(peminjaman.BukuId);
                if (buku != null)
                {
                    buku.Stok += 1;
                }

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "success",
                    data = pengembalian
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
