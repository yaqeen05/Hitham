using System.ComponentModel.DataAnnotations;

namespace Hitham.Models
{
    public class LanguageModel
    {

        [Key]
        public int Id { get; set; }
        public string Language { get; set; }
    }
}
