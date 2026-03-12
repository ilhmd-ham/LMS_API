namespace LMS_API.Dto
{
    public class PeminjamanDto
    {
        public int AnggotaId { get; set; }
        public int UserId { get; set; }
        public int BukuId { get; set; }
        public DateTime TanggalPinjam { get; set; } = DateTime.Now;
        public DateTime TanggalJatuhTempo { get; set; } = DateTime.Now;
    }
}
