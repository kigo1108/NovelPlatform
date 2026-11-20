using System.Threading.Tasks;

namespace NovelPlatform.Application.Interfaces
{
    public interface IStorageService
    {
        Task<string> UploadContentAsync(string objectName, string content);
        Task<string> GetContentAsync(string storageUrl);

        Task<string> UploadFileAsync(string objectName, Stream stream, string contentType, CancellationToken ct = default);
        Task<byte[]> GetFileBytesAsync(string objectName, CancellationToken ct = default);
        Task DeleteFileAsync(string objectName, CancellationToken ct = default);
    }
}
