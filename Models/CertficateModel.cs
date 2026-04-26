using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hitham.Models
{
    public partial class CertficateModel
    {
        public int Id { get; set; }

        [Display(Name = "Cirtificate")]
        [Required(ErrorMessage = "Cirtificate  is required !!!")]
        [Column(TypeName = "nvarchar(50)")]
        [StringLength(50, ErrorMessage = "Cirtificate  length must be between 3 and 50.", MinimumLength = 3)]
        public string? Cirtificate { get; set; }
        /// <summary>
        /// school=1, unvirsity=2
        /// </summary>
        /// 
        public int? Level { get; set; }
        public bool? Active { get; set; }
    }
}
