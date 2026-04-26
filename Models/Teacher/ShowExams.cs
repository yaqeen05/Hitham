namespace Hitham.Models.Teacher
{
    public class ShowExams
    {
        public long CEID { get; set; }

        public long? CourseId {  get; set; }
        public string Title { get; set; }
        public int? FinalRate { get; set; }
        public DateTime? Deadline { get; set; }
        public int? Duration { get; set; }
        public bool Active { get; set; }
    }
}
