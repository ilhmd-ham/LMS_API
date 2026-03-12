namespace LMS_API.Models
{
    public class Peminjaman
    {
        public int PeminjamanId { get; set; }
        public int AnggotaId { get; set; }
        public int UserId { get; set; }
        public int BukuId { get; set; }
        public string Status { get; set; } = "Dipinjam";
        public DateTime TanggalPinjam { get; set; } = DateTime.Now;
        public DateTime TanggalJatuhTempo { get; set; } = DateTime.Now;
        public Anggota? Anggota { get; set; }
        public User? User { get; set; }
        public Buku? Buku { get; set; }
    }
}
