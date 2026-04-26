using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hitham.Models
{
    public partial class CourseExamModel
    {
        public CourseExamModel()
        {
            tblCourseExamDetails = new HashSet<CourseExamDetailModel>();
        }

        public long CEID { get; set; }
        public long? CourseId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(50, ErrorMessage = "Title length must be between 0 and 50.", MinimumLength = 3)]
        [Display(Name = "Title")]
        public string Title { get; set; }

        //[StringLength(1000, ErrorMessage = "Title length must be between 0 and 1000.")]
        //public string? Chapters { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Final Rate must be a positive value.")]
        public int? FinalRate { get; set; }
        public DateTime? Cdate { get; set; }
        public DateTime? Deadline { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Duration must be a positive value.")]
        public int? Duration { get; set; }
        public bool Active { get; set; }
        public bool pagenationActive { get; set; }
        public bool IsAllowedShowAns { get; set; }

        [ForeignKey("CourseId")]
        public virtual CourseModel? Course { get; set; }

        [ForeignKey("CEID")]
        public virtual ICollection<CourseExamDetailModel> tblCourseExamDetails { get; set; }

        [ForeignKey("CEID")]
        public virtual ICollection<CourseExamChaptersModel> tblCourseExamChapters { get; set; }
    }
}
