namespace Hitham.DTO
{
    public class AnswerDTO
    {
        public long ExamId { get; set; }
        public int QuestionId { get; set; }
        public int SelectedOptionId { get; set; }


        public string? strAnswer {  get; set; }
    }


    public class MatchingPair
    {
        public string left { get; set; }
        public string right { get; set; }
    }
}
