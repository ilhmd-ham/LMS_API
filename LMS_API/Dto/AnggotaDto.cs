namespace LMS_API.Dto
{
    public class AnggotaDto
    {
        public string KodeAnggota { get; set; } = null!;
        public string Nama { get; set; } = null!;
        public string? Alamat { get; set; }
        public string? Telepon { get; set; }
        public string? Email { get; set; }
    }
}
