using System.ComponentModel.DataAnnotations;

namespace Hitham.ViewModel
{
    public class UserViewModel
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, ErrorMessage = "Your full name length must be between 3 and 100.", MinimumLength = 3)]
        [Display(Name = "Full Name")]
        public string? Fullname { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        [StringLength(10, ErrorMessage = "The length must be between 0 and 10.")]
        [Display(Name = "Gender")]
        public string? Gender { get; set; }

        public string? GroupName { get; set; }

        [Required(ErrorMessage = "User group is required.")]
        [Range(1, short.MaxValue, ErrorMessage = "Please select a valid user group.")]
        public short UserGroupId { get; set; }

        public bool Islocked { get; set; } = false;

        public string? Imageurl { get; set; }

        [Required(ErrorMessage = "Date of birth is required.")]
        [DataType(DataType.Date, ErrorMessage = "Enter a valid date.")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Date Of Birth")]
        public DateTime? Dob { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid certificate.")]
        public int? CertficateId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid region.")]
        public int? RegionId { get; set; }


        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z]).+$", ErrorMessage = "Password must contain both uppercase and lowercase letters.")]
        public string? Password { get; set; }
        public DateTime? CDate { get; set; }

    }

}
