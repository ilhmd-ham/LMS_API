using LMS_API.Models;
using Microsoft.EntityFrameworkCore;

namespace LMS_API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Anggota> Anggota => Set<Anggota>();
        public DbSet<Buku> Buku => Set<Buku>();
        public DbSet<Kategori> Kategori => Set<Kategori>();
        public DbSet<Penerbit> Penerbit => Set<Penerbit>();
        public DbSet<Peminjaman> Peminjaman => Set<Peminjaman>();
        public DbSet<Pengembalian> Pengembalian => Set<Pengembalian>();
    }
}
