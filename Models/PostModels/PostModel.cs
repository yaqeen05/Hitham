using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hitham.Models.PostModels
{
    public class PostModel
    {
        public int Id { get; set; }
        [MaxLength(100)]
        public string? Tilte { get; set; }
        [MaxLength(500)]
        public string? Description { get; set; }
        public string? youtubeLink { get; set; }
        public long CourseId { get; set; }
        public DateTime? CDate { get; set; } = DateTime.Now;

        public bool? IsHomeWork { get; set; }
        public int? HomeWorkMark { get; set; }

        public DateTime? LastDuration { get; set; }

        [ForeignKey("CourseId")]
        public CourseModel? Course { get; set; }
        public virtual ICollection<CommentModel>? Comments { get; set; }
        public virtual ICollection<FileModel>? FilesModel { get; set; }
        public virtual ICollection<ReplayModel>? ReplayModels { get; set; }
        public ICollection<Homwork>? Homworks { get; set; }

    }

}
