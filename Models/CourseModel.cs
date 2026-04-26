using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Hitham.Models.Teacher;
using Hitham.DTO;
using Hitham.Models.PostModels;

namespace Hitham.Models
{
    public partial class CourseModel
    {
        [Key]
        public long Id { get; set; }
        [MaxLength(40)]
        public required string CourseCode { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, ErrorMessage = "Title length must be between 0 and 100.", MinimumLength = 3)]
        [Display(Name = "Course Title")]
        public string Title { get; set; }

        [MaxLength(100)]
        public string? SubTitle { get; set; }
        [MaxLength(200)]
        public string? Description { get; set; } = String.Empty;

        [MaxLength(200)]
        public string? Img { get; set; } = String.Empty;
        public int? CertficateId { get; set; }
        public short? SemesterId { get; set; }
        public int? LangId { get; set; }
        public bool Islocked { get; set; } = false;
        public DateTime? CDate { get; set; } = DateTime.Now;
        public bool Examallowed { get; set; } = false;
        public long TeacherId { get; set; }

        [ForeignKey("TeacherId")]
        public virtual TeacherModel? Teacher { get; set; }

        [ForeignKey("SemesterId")]
        public virtual SemesterModel? Semester { get; set; }
        [ForeignKey("CertficateId")]
        public virtual CertficateModel? CertficateModel { get; set; }
        [ForeignKey("LangId")]
        public virtual LanguageModel? Language { get; set; }
        public virtual ICollection<CourseAbout>? CourseAbouts { get; set; }

        public virtual ICollection<JoinRequestModel>? JosinRequerMent { get; set; }

        public virtual ICollection<CourseExamModel>? tblCourseExams { get; set; }
        public virtual ICollection<QuestionModel>? tblQuestions { get; set; }
        public virtual ICollection<StudentCourseModel>? tblStudentCourses { get; set; }

        public virtual ICollection<PostModel>? PostModels { get; set; }


        public virtual ICollection<CourseDetails>? CourseFiles { get; set; }


        public CourseDTO GetCourseDTO()
        {
            return new CourseDTO
            {
                Id = Id,
                Title = Title,
                Img = Img,
                CertficateId = CertficateId,
                Semester = SemesterId,
                Islocked = Islocked,
                CDate = CDate,
                LangId = LangId,
                TeacherId = TeacherId,
                Examallowed = Examallowed,
                TeacherFullname = Teacher?.UserModel?.Fullname

            };
        }
    }
}
