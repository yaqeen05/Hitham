using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hitham.Models
{
    public partial class JoinRequestModel
    {
        [Key]
        public long JRID { get; set; }
        public long CourseId { get; set; }

        [StringLength(450, ErrorMessage = "Your full name length must be between 0 and 450.")]
        public long StudentId { get; set; }
        public DateTime? Cdate { get; set; }
        /// <summary>
        ///  0 : new   
        ///  1: Accepted
        ///  2: Rejicted
        ///  3:read
        /// </summary>
        public byte? StatusId { get; set; }

        [ForeignKey("CourseId")]
        public virtual CourseModel? Course { get; set; }

        [ForeignKey("StudentId")]
        public virtual StudentModel? Student { get; set; } = null!;
    }
}
