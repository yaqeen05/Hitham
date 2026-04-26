using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hitham.Models.PostModels
{
    public class ReplayModel
    {
        public int Id { get; set; }
        [MaxLength(200)]
        public string? Description { get; set; }
        public int CommentId { get; set; }
        public int postId { get; set; }

        public long userId { get; set; }

        public DateTime? CDate { get; set; } = DateTime.Now;

        [ForeignKey("CommentId")]
        public CommentModel? Comment { get; set; }

        [ForeignKey("userId")]
        public UserModel? User { get; set; }
        [ForeignKey("postId")]
        public PostModel? posts { get; set; }

    }
}
