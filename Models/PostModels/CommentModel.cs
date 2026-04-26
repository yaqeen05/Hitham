using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hitham.Models.PostModels
{
    public class CommentModel
    {
        public int Id { get; set; }
        [MaxLength(200)]
        public string Description { get; set; }

        public long userId { get; set; }
        public int PostId { get; set; }
        public DateTime? CDate { get; set; } = DateTime.Now;

        [ForeignKey("PostId")]
        public PostModel? Post { get; set; }

        [ForeignKey("userId")]
        public UserModel? User { get; set; }

        public virtual ICollection<ReplayModel>? ReplayModels { get; set; }

    }
}
