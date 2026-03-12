using System.Text.Json.Serialization;

namespace LMS_API.Models
{
    public class Anggota
    {
        public int AnggotaId { get; set; }
        public string KodeAnggota { get; set; } = null!;
        public string Nama { get; set; } = null!;
        public string? Alamat { get; set; }
        public string? Telepon { get; set; }
        public string? Email { get; set; }
        public DateTime TanggalDaftar { get; set; } = DateTime.Now!;
        [JsonIgnore]
        public ICollection<Peminjaman>? Peminjaman { get; set; }
    }
}
