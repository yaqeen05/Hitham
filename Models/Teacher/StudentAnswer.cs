namespace Hitham.Models.Teacher
{
    public class StudentAnswer
    {
		public long QuestionId { get; set; }
		public string? Question {  get; set; }
		public string? QuestionType { get; set; }

		public string? Answer { get; set; }
        public float? Answermark { get; set; }

        public float? QuestionMark { get; set; }
        public string? Result {  get; set; }
    }
}
