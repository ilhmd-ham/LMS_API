using LMS_API.Models;

namespace LMS_API.Dto
{
    public class BukuDto
    {
        public string Isbn { get; set; } = null!;
        public string Judul { get; set; } = null!;
        public string? Pengarang { get; set; }
        public int? TahunTerbit { get; set; }
        public int? KategoriId { get; set; }
        public int? PenerbitId { get; set; }
        public int? Stok { get; set; }
        public string? LokasiRak { get; set; }
    }
}
