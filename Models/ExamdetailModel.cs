using System.ComponentModel.DataAnnotations;

namespace Hitham.Models
{
    public partial class ExamdetailModel
    {
        public long Id { get; set; }
        public long? ExamId { get; set; }
        public int? Qid { get; set; }
        public int? Optionid { get; set; }

        public int? QuestionIndex { get; set; }

        [StringLength(100, ErrorMessage = "The length must be between 0 and 100.")]
        public string? Answer { get; set; }
        public float? Answermark { get; set; }

        public virtual ExamModel? Exam { get; set; }
    }
}
