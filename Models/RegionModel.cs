using System.ComponentModel.DataAnnotations;

namespace Hitham.Models
{
    public partial class RegionModel
    {

        public int Id { get; set; }

        [MaxLength(70, ErrorMessage = "The length must be between 3 and 70.")]
        public string Region { get; set; }

        [MaxLength(70, ErrorMessage = "The length must be between 3 and 70.")]
        public string ARegion { get; set; }

    }
}
