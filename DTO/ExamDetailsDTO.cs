using Hitham.DTO;

namespace Hitham.DTO
{
    public class ExamDetailsDTO
    {
        public int Duration { get; set; }
        public bool PaginationActive { get; set; }
        public int NumberMCQ { get; set; }
        public int NumberEssay { get; set; }

        public List<AnsweredQuestionDTO>? SelectedQuestions { get; set; }
    }
}
