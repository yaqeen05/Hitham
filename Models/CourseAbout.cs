using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hitham.Models
{
    public class CourseAbout
    {
        [Key]
        public long Id { get; set; }
        [MaxLength(200)]
        public string? Description { get; set; } = string.Empty;
        public long CourseId { get; set; }
        [ForeignKey("CourseId")]
        public CourseModel? Course { get; set; }
    }
}
