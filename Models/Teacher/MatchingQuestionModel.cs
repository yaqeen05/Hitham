using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hitham.Models.Teacher
{
    public partial class MatchingQuestionModel
    {
        public long Id { get; set; }

        [StringLength(255, ErrorMessage = "The length must be between 2 and 255.", MinimumLength = 2)]
        public string? MatchQuestionText { get; set; }

        public string? RightAnswer { get; set; }

        public long QuestionId { get; set; }
        [ForeignKey("QuestionId")]
        public virtual QuestionModel Question { get; set; }

        public string? MatchQuestionImage { get; set; }
        public string? RightAnswerImage { get; set; }

         public bool? IsEssential { get; set; }
    }
}
