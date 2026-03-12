namespace LMS_API.Models
{
    public class Pengembalian
    {
        public int PengembalianId { get; set; }
        public int PeminjamanId { get; set; }
        public DateTime TanggalKembali { get; set; } = DateTime.Now;
        public decimal? TotalDenda { get; set; }
        public Peminjaman? Peminjaman { get; set; }
    }
}
