using System.ComponentModel.DataAnnotations;

namespace Hitham.Models
{
    public class SemesterModel
    {
        [Key]
        public short Id { get; set; }

        public string Semester { get; set; }
    }
}
