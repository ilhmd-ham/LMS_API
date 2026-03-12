using System.Text.Json.Serialization;

namespace LMS_API.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = null!;
        public string? Password { get; set; }
        public int RoleId { get; set; }
        public Role? Role { get; set; }
        [JsonIgnore]
        public ICollection<Peminjaman>? Peminjaman { get; set; }
    }
}
