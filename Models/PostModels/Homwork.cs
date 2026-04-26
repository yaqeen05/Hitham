using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hitham.Models.PostModels
{
    public class Homwork
    {
        public int Id { get; set; }
        [Required]
        public int postId { get; set; }
        public DateTime CDate { get; set; } = DateTime.Now;
        public long StudentID { get; set; }
        public int? Mark { get; set; }
        [MaxLength(150, ErrorMessage = "Max length 150")]
        public string? Message { get; set; }
        public bool Satus { get; set; } = false;
        [ForeignKey("postId")]
        public PostModel? post { get; set; }
        [ForeignKey("StudentID")]
        public StudentModel? Student { get; set; }
        public ICollection<UploadFileHW>? FileHWs { get; set; }
    }
}
