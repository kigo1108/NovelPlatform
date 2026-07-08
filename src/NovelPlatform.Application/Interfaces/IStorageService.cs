using System.Threading.Tasks;

namespace NovelPlatform.Application.Interfaces
{
    public interface IStorageService
    {
        Task<string> UploadContentAsync(string objectName, string content);
        Task<string> GetContentAsync(string storageUrl);
    }
}
