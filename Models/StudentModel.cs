using System.ComponentModel.DataAnnotations;
using Hitham.Models.PostModels;

namespace Hitham.Models
{
    public partial class StudentModel
    {
        public StudentModel()
        {
            tblStudentCourses = new HashSet<StudentCourseModel>();
        }

        [Key]
        [Display(Name = "User")]
        public long StudentId { get; set; }

        [StringLength(100, ErrorMessage = "The length must be between 2 and 100.", MinimumLength = 2)]
        public string? Optionlemail { get; set; }

        public virtual UserModel? UserModel { get; set; }
        public virtual ICollection<StudentCourseModel> tblStudentCourses { get; set; }
        public virtual ICollection<JoinRequestModel>? JoinRequestModels { get; set; }

        public virtual ICollection<Homwork>? Homworks { get; set; }
    }
}
