namespace Hitham.Utility
{
    public static class ConstantVals
    {

        public const string DefaultImageName = "default_image_user.jpg";

        public static class ImagesContrains
        {
            public static string UsersFolderPath = @"/Images/Users/";
            public static int ImgSize = 3;
            public static string[] allowfileExtension = new[] { ".jpg", ".jpeg", ".png", ".avif", ".webp" };

            public static string GetUserImageName(string userid,string ModelFileName)
            {
                //string FileName = Guid.NewGuid() + Path.GetExtension(ModelFileName);
                string FileName = "user_"+userid + Path.GetExtension(ModelFileName);

                return FileName;
            }

        }
    }
}
