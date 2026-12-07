using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using ZivraPlatformAPI.Interfaces.Services;

namespace ZivraPlatformAPI.Services
{
    public class VideoUploadService : IVideoUploadService
    {
        private readonly BlobServiceClient _blobServiceClient;
        private readonly string _containerName;
        private readonly ILogger<VideoUploadService> _logger;
        private readonly IWebHostEnvironment _environment;

        public VideoUploadService(IConfiguration configuration, ILogger<VideoUploadService> logger, IWebHostEnvironment environment)
        {
            _logger = logger;
            _environment = environment;

            var endpoint =
                configuration["AZURE_STORAGE_BLOB_ENDPOINT"];

            var sasToken =
                configuration["AZURE_STORAGE_SAS_TOKEN"];

            if (string.IsNullOrWhiteSpace(endpoint))
                throw new Exception("Missing AZURE_STORAGE_BLOB_ENDPOINT");

            if (string.IsNullOrWhiteSpace(sasToken))
                throw new Exception("Missing AZURE_STORAGE_SAS_TOKEN");

            var blobUri = new Uri($"{endpoint}?{sasToken}");

            _blobServiceClient = new BlobServiceClient(blobUri);

            _containerName =
                configuration["AzureBlobStorage:VideoContainerName"]
                ?? "videos";
        }

        public async Task<string> UploadVideoAsync(Stream videoStream, string fileName, string contentType)
        {
            try
            {
                _logger.LogInformation("Starting upload for file: {FileName} with content type: {ContentType}", fileName, contentType);

                var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
                await containerClient.CreateIfNotExistsAsync();

                var blobClient = containerClient.GetBlobClient(fileName);

                var uploadOptions = new BlobUploadOptions
                {
                    HttpHeaders = new BlobHttpHeaders { ContentType = contentType },
                    TransferOptions = new Azure.Storage.StorageTransferOptions
                    {
                        MaximumTransferSize = 4 * 1024 * 1024,
                        InitialTransferSize = 4 * 1024 * 1024
                    }
                };

                await blobClient.UploadAsync(videoStream, uploadOptions);

                var blobName = fileName;
                _logger.LogInformation(
                    "Successfully uploaded file: {FileName} to container {Container}",
                    blobName,
                    _containerName
                );

                return blobName;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while uploading the video {FileName} to Azure Blob Storage.", fileName);
                throw;
            }
        }
    }
}
