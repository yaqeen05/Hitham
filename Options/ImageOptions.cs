namespace Hitham.Options
{
    public class UploadOptions
    {
        public string[] imgAllowedExtensions { get; set; }
        public int imgFileSize { get; set; } = 1 ; // 1MB
        public static string imgAccept { get; set; } = "image/*";
        public string imgBase { get; set; } = "images";

        public string[] docAllowedExtensions { get; set; }
        public int docFileSize { get; set; } = 1; // 1MB
        public static string docAccept { get; set; } = "image/*";
        public string docBase { get; set; } = "images";
    }
}
