using System.ComponentModel.DataAnnotations;

namespace Hitham.ViewModel
{
    public class VerifyEmailVM
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress]
        public string Email { get; set; }
    }
}
