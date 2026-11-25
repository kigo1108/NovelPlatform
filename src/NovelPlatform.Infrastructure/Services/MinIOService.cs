using Microsoft.Extensions.Configuration;
using Minio;
using Minio.DataModel.Args;
using NovelPlatform.Application.Interfaces;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace NovelPlatform.Infrastructure.Services
{
    public class MinIOService : IStorageService
    {
        private readonly IMinioClient _minioClient;
        private readonly string _bucketName;

        public MinIOService(IConfiguration configuration)
        {
            // 1. Đọc cấu hình từ appsettings.json
            var endpoint = configuration["MinIO:Endpoint"];
            var accessKey = configuration["MinIO:AccessKey"];
            var secretKey = configuration["MinIO:SecretKey"];
            _bucketName = configuration["MinIO:BucketName"] ?? "novelplatform";

            if (string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(accessKey) || string.IsNullOrWhiteSpace(secretKey))
            {
                throw new InvalidOperationException();
            }

            // 2. Khởi tạo SDK MinioClient
            _minioClient = new MinioClient()
                .WithEndpoint(endpoint)
                .WithCredentials(accessKey, secretKey)
                .WithSSL(endpoint.Contains("cloudflarestorage.com"))
                .Build();
        }

        public async Task<string> UploadContentAsync(string objectName, string content)
        {
            // Chuyển chuỗi Text thành dạng Byte Stream để chuẩn bị upload
            byte[] contentBytes = Encoding.UTF8.GetBytes(content);
            using var stream = new MemoryStream(contentBytes);

            // Cấu hình tham số upload của MinIO
            var putObjectArgs = new PutObjectArgs()
                .WithBucket(_bucketName)
                .WithObject(objectName)
                .WithStreamData(stream)
                .WithObjectSize(stream.Length)
                .WithContentType("text/plain");

            // Thực thi upload
            await _minioClient.PutObjectAsync(putObjectArgs).ConfigureAwait(false);

            // Trả về chính cái đường dẫn (objectName) để ta lưu vào Database
            return objectName;
        }

        public async Task<string> GetContentAsync(string storageUrl)
        {
            using var memoryStream = new MemoryStream();

            // Cấu hình tham số tải về
            var getObjectArgs = new GetObjectArgs()
                .WithBucket(_bucketName)
                .WithObject(storageUrl)
                .WithCallbackStream((stream) =>
                {
                    // Copy luồng dữ liệu tải về vào memoryStream
                    stream.CopyTo(memoryStream);
                });

            // Thực thi tải
            await _minioClient.GetObjectAsync(getObjectArgs).ConfigureAwait(false);

            // Đọc từ MemoryStream ngược ra thành chuỗi Text
            memoryStream.Position = 0;
            using var reader = new StreamReader(memoryStream, Encoding.UTF8);
            return await reader.ReadToEndAsync();
        }

        public async Task<string> UploadFileAsync(string objectName, Stream stream, string contentType, CancellationToken ct = default)
        {
            var putArgs = new PutObjectArgs()
                .WithBucket(_bucketName)
                .WithObject(objectName)
                .WithStreamData(stream)
                .WithObjectSize(stream.Length)
                .WithContentType(contentType);

            await _minioClient.PutObjectAsync(putArgs, ct);
            return objectName;
        }

        public async Task<byte[]> GetFileBytesAsync(string objectName, CancellationToken ct = default)
        {
            using var ms = new MemoryStream();
            var getAgrs = new GetObjectArgs()
                .WithBucket(_bucketName)
                .WithObject(objectName)
                .WithCallbackStream(Stream => Stream.CopyTo(ms));
            await _minioClient.GetObjectAsync(getAgrs, ct);
            return ms.ToArray();
        }

        public async Task DeleteFileAsync(string objectName, CancellationToken ct = default)
        {
            var removeArgs = new RemoveObjectArgs()
                .WithBucket(_bucketName)
                .WithObject(objectName);
            await _minioClient.RemoveObjectAsync(removeArgs, ct);
        }
    }
}
