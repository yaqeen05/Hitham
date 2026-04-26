namespace Hitham.Models.Teacher
{
    public class ExportImage
    {
        public static string exportImage(IFormFile ImageUrl, string subfolduer, IConfiguration con, IWebHostEnvironment hostEnvironment, string? filepath = "", bool isfile = false)
        {
            if (ImageUrl is not null)
            {
                string subFolderPath = con.GetSection("uploading:FolderCourse").Value!;
                int filesize = con.GetSection("uploading:allowedFileSize").Get<int>()!;
                string[] allowfileExtension = con.GetSection("uploading:allowedFileExtension").Get<string[]>()!;
                if (ImageUrl.Length > filesize * 1024 * 1024)
                {
                    throw new Exception("File size is greate than 5MB");

                }

                if (isfile == false)
                {
                    if (!allowfileExtension.Contains(Path.GetExtension(ImageUrl.FileName)))
                    {
                        throw new Exception("Extension file is uncourect");
                    }

                }

                string fileExtension = Path.GetExtension(ImageUrl.FileName);
                string FileName = Guid.NewGuid().ToString() + fileExtension;
                if (filepath == "")
                {

                    using (var results = new FileStream(Path.Combine(hostEnvironment.WebRootPath, subFolderPath, subfolduer, FileName), FileMode.Create))
                    {
                        ImageUrl.CopyTo(results);
                    }
                    ;


                    return $"/{FileName}";
                }
                else
                {
                    using (var results = new FileStream(Path.Combine(hostEnvironment.WebRootPath, subFolderPath, subfolduer, filepath!, FileName), FileMode.Create))
                    {
                        ImageUrl.CopyTo(results);
                    }
                    ;


                    return $"/{subFolderPath}/{subfolduer}/{filepath}/{FileName}";
                }
            }
            return "";

        }
        public static bool CreateFolder(string SubFolder, string folderName, IWebHostEnvironment hostEnvironment, string? antherFolder = "")
        {
            if (string.IsNullOrWhiteSpace(folderName))
                return false;

            try
            {
                string wwwrootPath = Path.Combine(hostEnvironment.WebRootPath, SubFolder, folderName);
                Console.WriteLine(wwwrootPath);

                try
                {
                    Directory.CreateDirectory(wwwrootPath);
                }
                catch
                {

                }
                if (antherFolder != "")
                {
                    string r = Path.Combine(wwwrootPath, antherFolder!);

                    try
                    {

                        Directory.CreateDirectory(r);
                    }
                    catch
                    {

                    }

                }
                return true;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating folder: {ex.Message}");
                return false;
            }
        }


    }
}
