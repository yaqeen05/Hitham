using Hitham.Models;
using Hitham.Models.Teacher;
namespace Hitham.DTO
{
    public class QuestionDTO
    {
        public long Id { get; set; }

        public long? CourseId { get; set; }

        public string? Type { get; set; }

        public string? Title { get; set; }
        public string? Text { get; set; }

        public string? Img { get; set; }

        public string? Right { get; set; }

        public long? RightOptionId { get; set; }
        public string? Chapter { get; set; }
        public string? Subchapter { get; set; }
        public float? Marks { get; set; }

        public ICollection<OptionModel> tblOptions { get; set; }

        public List<MatchingQuestionModel> tblMatchingQuestions { get; set; }
        // public IFormFile? ImageFile { get; set; }

        public QuestionDTO()
        {
            tblOptions = new HashSet<OptionModel>();
        }

        public QuestionModel GetQuestionModel()
        {


            return new QuestionModel
            {
                Id = Id,
                Text = Text,
                Title = Title,
                Chapter = Chapter,
                Subchapter = Subchapter,
                CourseId = CourseId,
                Img = Img,
                RightAnswer = Right,
                RightOptionId = RightOptionId,
                Marks = Marks,
                //Type = ,
                tblOptions = tblOptions,
            };
        }

    }
}
