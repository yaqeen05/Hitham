namespace Hitham.DTO
{
    public class CourseDTO
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string? Img { get; set; }
        public int? CertficateId { get; set; }
        public int? Semester { get; set; }
        public bool? Islocked { get; set; }
        public DateTime? CDate { get; set; }
        public int? LangId { get; set; }
        public bool Examallowed { get; set; }
        public long? TeacherId { get; set; }
        public string? TeacherFullname { get; set; }


    }
}
