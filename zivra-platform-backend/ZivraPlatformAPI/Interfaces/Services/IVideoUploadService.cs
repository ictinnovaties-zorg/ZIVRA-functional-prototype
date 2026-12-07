using System.IO;
using System.Threading.Tasks;

namespace ZivraPlatformAPI.Interfaces.Services
{
    public interface IVideoUploadService
    {
        Task<string> UploadVideoAsync(System.IO.Stream videoStream, string fileName, string contentType);
    }
}
