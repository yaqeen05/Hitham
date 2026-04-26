using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace Hitham.Models
{
    public partial class TeacherModel
    {
        public TeacherModel()
        {
            tblCourses = new HashSet<CourseModel>();
        }

        [Key]
        [Display(Name = "User")]
        public long TeacherId { get; set; }
 
        public int? SpecializationId { get; set; }

        public virtual UserModel? UserModel { get; set; }
        public virtual ICollection<CourseModel> tblCourses { get; set; }
    }
}
