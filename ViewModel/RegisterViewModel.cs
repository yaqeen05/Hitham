using System.ComponentModel.DataAnnotations;
using Hitham.Models;

namespace Hitham.ViewModel
{
    public class RegisterViewModel
    {
        [Required]
        [Display(Name = "Full Name")]
        [MaxLength(20)]
        public string FullName { get; set; }

        [Required]
        [MaxLength(20)]
        public string Gender { get; set; }
        [Required]
        [DataType(DataType.EmailAddress)]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Your Date Of Birth is required !")]
        [Display(Name = "Date Of Birth")]
        [DataType(DataType.Date, ErrorMessage = "Enter a vaild date ")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? Dob { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Confim Password")]
        [Compare("Password", ErrorMessage = "The passwords entered do not match. Please try again.")]
        public string? ConFimPassword { get; set; }

        [DataType(DataType.ImageUrl)]
        [Display(Name = "Image Url")]
        public IFormFile? ImageUrl { get; set; }
        public string? GoogleId { get; set; }
        public int? RegionId { get; set; }
        public int? CertificateId { get; set; }


        public List<CertficateModel>? Certificates { get; set; }

        public List<RegionModel>? regions { get; set; }

    }
}
