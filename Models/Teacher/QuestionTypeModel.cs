using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Hitham.Models.Teacher
{
    public partial class QuestionTypeModel
    {
        public QuestionTypeModel()
        {
            //tblQuestions = new HashSet<QuestionModel>();
        }

        [Key]
        public short Id { get; set; }

        [StringLength(20, ErrorMessage = "The length must be between 0 and 20.")]
        public string Type { get; set; } = null!;
        public string? TypeA { get; set; }
        public bool? Active { get; set; }
        public byte? Order { get; set; }

        public string? Img { get; set; }

        [NotMapped]
        public IFormFile? ImageFile { get; set; }
        [JsonIgnore]

        public virtual ICollection<QuestionModel> tblQuestions { get; set; }
    }
}
