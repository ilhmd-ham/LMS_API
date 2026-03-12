using System.Text.Json.Serialization;

namespace LMS_API.Models
{
    public class Buku
    {
        public int BukuId { get; set; }
        public string Isbn { get; set; } = null!;
        public string Judul { get; set; } = null!;
        public string? Pengarang { get; set; }
        public int? TahunTerbit { get; set; }
        public int? KategoriId { get; set; }
        public int? PenerbitId { get; set; }
        public int? Stok { get; set; }
        public string? LokasiRak { get; set; }
        public Kategori? Kategori { get; set; }
        public Penerbit? Penerbit { get; set; }
        [JsonIgnore]
        public ICollection<Peminjaman>? Peminjaman { get; set; }
    }
}
