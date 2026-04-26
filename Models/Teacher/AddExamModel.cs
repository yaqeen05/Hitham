using System.ComponentModel.DataAnnotations;

namespace Hitham.Models.Teacher
{
    public class AddExamModel
    {
        public long? CEID { get; set; }
        public long? CourseId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [Display(Name = "Title")]
        public string Title { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Final Rate must be a positive value.")]
        public int? FinalRate { get; set; }
        public DateTime? Cdate { get; set; } = DateTime.Now;

        [Required]
        public DateTime? Deadline { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Duration must be a positive value.")]
        public int? Duration { get; set; }
        public bool Active { get; set; }
        public bool pagenationActive { get; set; }

        public bool IsAllowedShowAns { get; set; }
        public List<string>? Chapters { get; set; } = new List<string>();


        public List<DetailInputModel> Details { get; set; } = new List<DetailInputModel>();
        public List<string> SelectedChapters { get; set; } = new List<string>();

    }

    public class DetailInputModel
    {
        public string Type { get; set; }
        public int? Count { get; set; }
    }
}