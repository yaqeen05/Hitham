namespace Hitham.DTO
{

    public class JoinRequestDTO
    {
        public long JRID { get; set; }
        public long CourseId { get; set; }
        public long StudentId { get; set; }
        public DateTime? Cdate { get; set; }
        public byte? StatusId { get; set; }
        public string Title { get; set; }
        public string? courseImage { get; set; }
        public string? Imageuser { get; set; }
        public string? Fullname { get; set; }
    }
}
