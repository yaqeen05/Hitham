
namespace Hitham.Services
{
    public interface IUploadService
    {
        string? Upload(IFormFile formFile, string subFolder = "products");
    }
}