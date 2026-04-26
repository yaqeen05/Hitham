using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hitham.Models.PostModels
{
    public class FileModel
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(100)]
        [Required]
        public string? FileName { get; set; }
        [MaxLength(100)]
        [Required]
        public string? FilePath { get; set; }
        public int PostId { get; set; }
        [ForeignKey("PostId")]
        public PostModel? Post { get; set; }

    }
}
