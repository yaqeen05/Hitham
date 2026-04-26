using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Hitham.Models.PostModels;
using Microsoft.AspNetCore.Identity;

namespace Hitham.Models
{
    public partial class UserModel : IdentityUser<long>
    {
        //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        // public long LuId { get; set; }

        [Required(ErrorMessage = "Your full name is required")]
        [Column(TypeName = "nvarchar(100)")]
        [StringLength(100, ErrorMessage = "Your full name length must be between 0 and 100.", MinimumLength = 3)]
        [Display(Name = "Full Name")]
        public string? Fullname { get; set; }


        [Required(ErrorMessage = "Your Date Of Birth is required !")]
        [Display(Name = "Date Of Birth")]
        [DataType(DataType.Date, ErrorMessage = "Enter a vaild date ")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? Dob { get; set; }

        //[StringLength(100, ErrorMessage = "Your full name length must be between 0 and 100.")]
        //[Display(Name = "Department")]
        //public string? Department { get; set; }

        public int? CertficateId { get; set; }

        [MaxLength(100,ErrorMessage = "image url cannot exceed 100 characters.")]
        public string? Imageurl { get; set; }

        [StringLength(10, ErrorMessage = "The length must be between 0 and 10.")]
        [Required(ErrorMessage = "Your gender is required !")]
        [Display(Name = "Gender")]
        public string? Gender { get; set; }
        public DateTime? CDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "User type is required !")]
        public short UserGroupId { get; set; }

        public int? RegionId { get; set; }
        public bool Islocked { get; set; } = false;
        public virtual RegionModel? Region { get; set; }
        public TeacherModel Teacher { get; set; } = null!;

        public StudentModel Student { get; set; } = null!;

        [ForeignKey("CertficateId")]
        public virtual CertficateModel? Certificate { get; set; } = null!;


        [ForeignKey("UserGroupId")]
        public UserGroupModel UserGroup { get; set; } = null!;

        [MaxLength(50, ErrorMessage = "kid cannot exceed 50 characters.")]

        public string? kid { get; set; } = string.Empty;

        [MaxLength(25, ErrorMessage = "TelegramChat Id cannot exceed 25 characters.")]

        public string? TelegramChatId { get; set; }

        public virtual ICollection<CommentModel>? commentModels { get; set; }
        public virtual ICollection<ReplayModel>? ReplayModels { get; set; }




    }
}
