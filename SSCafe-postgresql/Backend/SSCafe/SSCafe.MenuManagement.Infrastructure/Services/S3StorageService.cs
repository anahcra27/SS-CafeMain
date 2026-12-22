
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using SSCafe.MenuManagement.Application.Interfaces;

namespace SSCafe.MenuManagement.Infrastructure.Services
{
    public class S3StorageService : IFileStorageService
    {
        private readonly IAmazonS3 _s3Client;
        private readonly string _bucketName;
        private readonly string _region;

        public S3StorageService(
            IAmazonS3 s3Client,
            IConfiguration configuration)
        {
            _s3Client = s3Client;

            _bucketName = configuration["AWS:BucketName"]
                ?? throw new InvalidOperationException(
                    "AWS BucketName is missing."
                );

            _region = configuration["AWS:Region"]
                ?? throw new InvalidOperationException(
                    "AWS Region is missing."
                );
        }

        public async Task<string> UploadFileAsync(
            IFormFile file,
            string folderName)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException(
                    "Please select a valid file."
                );

            var cleanFileName = Path.GetFileName(file.FileName)
                .Replace(" ", "_");

            var safeFolderName = folderName.Trim('/')
                .Replace("\\", "/");

            var fileKey =
                $"{safeFolderName}/{Guid.NewGuid()}_{cleanFileName}";

            using var stream = file.OpenReadStream();

            var request = new PutObjectRequest
            {
                BucketName = _bucketName,
                Key = fileKey,
                InputStream = stream,
                ContentType = string.IsNullOrWhiteSpace(file.ContentType)
                    ? "application/octet-stream"
                    : file.ContentType
            };

            await _s3Client.PutObjectAsync(request);

            return $"https://{_bucketName}.s3.{_region}.amazonaws.com/{Uri.EscapeDataString(fileKey).Replace("%2F", "/")}";
        }

        public async Task DeleteFileAsync(string fileUrl)
        {
            if (string.IsNullOrWhiteSpace(fileUrl) ||
                !Uri.TryCreate(fileUrl, UriKind.Absolute, out var uri))
            {
                return;
            }

            var fileKey = Uri.UnescapeDataString(
                uri.AbsolutePath.TrimStart('/')
            );

            var request = new DeleteObjectRequest
            {
                BucketName = _bucketName,
                Key = fileKey
            };

            await _s3Client.DeleteObjectAsync(request);
        }
    }
}
