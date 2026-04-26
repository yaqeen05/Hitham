using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hitham.Models.PostModels
{
    public class UploadFileHW
    {
        public int Id { get; set; }
        [MaxLength(100)]
        [Required]
        public string? FilePath { get; set; }
        public string? FileName { get; set; }
        public int HomworkId { get; set; }
        [ForeignKey("HomworkId")]
        public Homwork? Hw { get; set; }


    }
}
