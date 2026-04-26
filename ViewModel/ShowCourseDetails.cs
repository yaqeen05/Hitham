using Hitham.Models;
using Hitham.Models.PostModels;

namespace Hitham.ViewModel
{
    public class ShowCourseDetails
    {
        public CourseModel Course { get; set; }
        public UserModel TeacherDetails { get; set; }
        public List<CourseAbout> CourseAbouts { get; set; }
        public IFormFile ImageUrl { get; set; }
        public List<UserModel> StudentDetails { get; set; }
        public List<RegionModel> regions { get; set; }
        public List<JoinRequestModel> JoinRequests { get; set; }

        public List<PostModel>? PostModels { get; set; }


    }


}
