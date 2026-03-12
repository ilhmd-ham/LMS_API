using System.Text.Json.Serialization;

namespace LMS_API.Models
{
    public class Penerbit
    {
        public int PenerbitId { get; set; }
        public string Nama { get; set; } = null!;
        public string? Alamat { get; set; }
        public string? Telepon { get; set; }
        [JsonIgnore]
        public ICollection<Buku>? Buku { get; set; }
    }
}
