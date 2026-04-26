using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Hitham.DTO;
using Hitham.Models;
using Newtonsoft.Json;

namespace Hitham.Models.Teacher
{
    public partial class QuestionModel
    {
        public QuestionModel()
        {
            tblOptions = new HashSet<OptionModel>();
        }

        public long Id { get; set; }

        public long? CourseId { get; set; }
        [Range(1, 20, ErrorMessage = "TypeId must be between 1 and 20.")]

        public short TypeId { get; set; }


        [StringLength(20, ErrorMessage = "The length must be between 2 and 20.", MinimumLength = 2)]
        public string? Chapter { get; set; }

        [StringLength(20, ErrorMessage = "The length must be between 2 and 20.", MinimumLength = 2)]

        public string? Subchapter { get; set; }

        [StringLength(255, ErrorMessage = "The length must be between 2 and 255.", MinimumLength = 2)]

        public string? Title { get; set; }
        public string? Text { get; set; }

        [StringLength(255, ErrorMessage = "The length must be between 2 and 50.")]

        public string? Img { get; set; }

        [StringLength(100, ErrorMessage = "The length must be between 0 and 100.")]
        public string? RightAnswer { get; set; }
        public long? RightOptionId { get; set; }

        public float? Marks { get; set; } = 1;

        [ForeignKey("CourseId")]
        public virtual CourseModel? Course { get; set; }

        [ForeignKey("TypeId")]
        public virtual QuestionTypeModel? QuestionType { get; set; }
        [JsonProperty("Options")]

        public virtual ICollection<OptionModel> tblOptions { get; set; }
        [JsonProperty("SubQuestions")]
        public virtual ICollection<MatchingQuestionModel> tblMatchingQuestions { get; set; }
        public QuestionDTO GetQuestionDTO()
        {
            return new QuestionDTO
            {
                Id = Id,
                Text = Text,
                Title = Title,
                Chapter = Chapter,
                Subchapter = Subchapter,
                CourseId = CourseId,
                Img = Img,
                Right = RightAnswer,
                Marks = Marks,
                Type = QuestionType.Type,
                tblOptions = tblOptions,
            };
        }


        [NotMapped]
        public bool IsSelected { get; set; }
    }
}
