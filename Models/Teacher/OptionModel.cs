using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Hitham.Models.Teacher
{
    public partial class OptionModel
    {
        public long Id { get; set; }

        // ربط الخيار بالسؤال الرئيسي
        public long? QuestionId { get; set; }

        //// ربط الخيار بالسؤال الفرعي
        //public long? SubQuestionId { get; set; }

        [StringLength(100, ErrorMessage = "The length must be between 0 and 100.")]
        public string? Option { get; set; }

        public bool IsRight { get; set; } = false;
        public int? Order { get; set; }

        [StringLength(50, ErrorMessage = "The length must be between 0 and 50.")]
        public string? Img { get; set; }
        ////public long? MatchingOptionId { get; set; }
        [JsonIgnore]
        [ForeignKey("QuestionId")]
        public virtual QuestionModel? Question { get; set; }

        //[JsonIgnore]
        //[ForeignKey("SubQuestionId")]
        //public virtual SubQuestionModel? SubQuestion { get; set; }  // العلاقة مع SubQuestion

        [NotMapped]
        public bool IsDeleted { get; set; }
    }
}
