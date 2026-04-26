namespace Hitham.ViewModel
{
    public class UserCourseViewModel
    {
        public long CourseId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string SubTitle { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }

        public bool Islocked { get; set; } = false;

        public bool IsTeacher { get; set; }
        public int StudentsCount { get; set; }

        public string? CourseCode { get; set; }
        public string? TeacherName { get; set; }
    }

}
