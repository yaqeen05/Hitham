namespace SportProductsAPI.Models
{
    public class QuestionQueryParamters : QueryParameters
    {
        public long? Id { get; set; }
        public long? CourseId { get; set; }
        public string? Chapter { get; set; } = string.Empty;
        public string? SearchTearm { get; set; } = string.Empty;
    }
}
