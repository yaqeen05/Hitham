using System.ComponentModel.DataAnnotations.Schema;

namespace Hitham.Models
{
    public class CourseDetails
    {

        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Subtitle { get; set; }
        public string? FilePath { get; set; }
        public string? Url { get; set; }
        public DateTime CD { get; set; } = DateTime.Now;
        public long CourseId { get; set; }
        [ForeignKey(nameof(CourseId))]
        public CourseModel? Course { get; set; }

        [NotMapped]
        public IFormFile? File { get; set; }


    }
}
