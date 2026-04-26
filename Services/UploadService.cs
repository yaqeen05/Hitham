using Hitham.Options;
using Microsoft.Extensions.Options;

namespace Hitham.Services
{
    public class UploadService : IUploadService
    {

        private readonly IWebHostEnvironment _environment;
        private readonly UploadOptions _imageOptions;

        public UploadService(IOptions<UploadOptions> imageOptions, IWebHostEnvironment environment)
        {
            this._environment = environment;
            this._imageOptions = imageOptions.Value;
        }
        public string? Upload(IFormFile formFile, string subFolder="products")
        {
            string imgUrl = string.Empty;

            // validation
            if (formFile.Length > (_imageOptions.imgFileSize * 1024*1024))
            {
                throw new Exception($"Allowed file size {_imageOptions.imgFileSize} MB");
            }


            if (!_imageOptions.imgAllowedExtensions.Contains(Path.GetExtension(formFile.FileName)))
            {
                throw new Exception($"Allowed file type  {string.Join(",", _imageOptions.imgAllowedExtensions)} ");
            }

            // save image
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(formFile.FileName);
            var filePath = Path.Combine(_environment.WebRootPath, _imageOptions.imgBase, subFolder, fileName);
            using (var filestream = System.IO.File.Create(filePath))
            {
                formFile.CopyTo(filestream);
            }

            return $"/{_imageOptions.imgBase}/{subFolder}/{fileName}";
        }
    }
}
