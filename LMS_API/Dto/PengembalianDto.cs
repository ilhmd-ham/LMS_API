namespace LMS_API.Dto
{
    public class PengembalianDto
    {
        public int PeminjamanId { get; set; }
        public DateTime TanggalKembali { get; set; } = DateTime.Now;
    }
}
