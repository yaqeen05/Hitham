using System.ComponentModel.DataAnnotations;

namespace Hitham.Models
{
    public class CourseExamChaptersModel
    {
        public int Id { get; set; }
        public long? CEID { get; set; }

        [StringLength(30, ErrorMessage = "The length must be between 0 and 20.")]
        public string? Chapter { get; set; }
    }
}
