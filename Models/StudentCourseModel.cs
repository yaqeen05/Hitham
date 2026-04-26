using System.ComponentModel.DataAnnotations.Schema;

namespace Hitham.Models
{
    public partial class StudentCourseModel
    {
        public StudentCourseModel()
        {
            tblExams = new HashSet<ExamModel>();
        }

        public long SCID { get; set; }
        public long StudentId { get; set; }
        public long? CourseId { get; set; }
        public byte? statusid { get; set; } = 0;
        public bool Islocked { get; set; } = false;
        public DateTime? Cdate { get; set; }

        [ForeignKey("CourseId")]
        public virtual CourseModel? Course { get; set; }

        [ForeignKey("StudentId")]
        public virtual StudentModel Student { get; set; } = null!;
        public virtual ICollection<ExamModel> tblExams { get; set; }
    }
}
