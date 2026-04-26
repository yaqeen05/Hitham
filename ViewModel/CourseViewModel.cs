using Hitham.Models;

namespace Hitham.ViewModel
{
    public class CourseViewModel
    {
        public CourseModel Course { get; set; }
        public IFormFile? ImageUrl { get; set; }

        public List<CourseModel>? Courses { get; set; }

        public List<SemesterModel>? Semesters { get; set; }
        public List<CertficateModel>? Certficate { get; set; }
        public List<LanguageModel>? Language { get; set; }



    }
}
