using System.ComponentModel.DataAnnotations;
using Hitham.Models;

namespace Hitham.ViewModel
{
    public class EditProfileVM
    {

        [Required]
        [Display(Name = "Full Name")]
        [MaxLength(20)]
        public string FullName { get; set; }

        public int? CertificateId { get; set; }
        public int? RegoinId { get; set; }

        [DataType(DataType.ImageUrl)]
        [Display(Name = "Image Url")]
        public IFormFile? ImageUrl { get; set; }

        [MaxLength(100)]
        [DataType(dataType: DataType.Password)]
        [Display(Name = "Current Password")]
        public string? CurrentPassword { get; set; }

        [MinLength(8)]
        [MaxLength(100)]
        [DataType(dataType: DataType.Password)]
        [Display(Name = "New Password")]
        public string PhoneNumber { get; set; }  

        public string? NewPassword { get; set; }
        [MinLength(8)]
        [MaxLength(100)]
        [DataType(dataType: DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("NewPassword")]
        public string? ConFirmPassword { get; set; }

        public DateTime? Dob { get; set; }

        public List<CertficateModel>? Certificates { get; set; }

        public List<RegionModel>? regions { get; set; }
    }
}
