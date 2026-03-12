using System.Text.Json.Serialization;

namespace LMS_API.Models
{
    public class Kategori
    {
        public int KategoriId { get; set; }
        public string? Nama { get; set; } = null!;
        [JsonIgnore]
        public ICollection<Buku>? Buku { get; set; }
    }
}
