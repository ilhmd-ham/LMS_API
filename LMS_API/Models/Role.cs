using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LMS_API.Models
{
    public class Role
    {
        [Key]
        public int RoleID { get; set; }

        [Required]
        public string Nama { get; set; } = null!;

        [JsonIgnore]
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
