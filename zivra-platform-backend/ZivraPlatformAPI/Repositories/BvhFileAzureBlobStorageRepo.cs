using System.Text;
using _24s1_qsd_server.Exceptions.BvhFile;
using Azure;
using Azure.Storage.Blobs;
using ZivraPlatformAPI.Interfaces.Repositories;
using ZivraPlatformAPI.Models.BVH;

namespace ZivraPlatformAPI.Repository
{
    public class BvhFileAzureBlobStorageRepo : IBvhFileBlobStorageRepo
    {
        private readonly BlobContainerClient _containerClient;
        private readonly ILogger _logger;
        private const string ContainerName = "bvh-container-storage";

        public BvhFileAzureBlobStorageRepo(ILogger<BvhFileAzureBlobStorageRepo> logger, IConfiguration configuration)
        {
            _logger = logger;

            // 1. Haal de endpoint op en verwijder een eventuele '/' op het einde
            var blobEndpoint = Environment.GetEnvironmentVariable("AZURE_STORAGE_BLOB_ENDPOINT")
                ?.TrimEnd('/')
                ?? throw new InvalidOperationException("Blob endpoint not configured");

            // 2. Haal de SAS token op
            var sasToken = Environment.GetEnvironmentVariable("AZURE_STORAGE_SAS_TOKEN")
                ?? throw new InvalidOperationException("SAS token not configured");

            // 3. Zorg ervoor dat de token altijd met een '?' begint
            if (!sasToken.StartsWith("?"))
            {
                sasToken = "?" + sasToken;
            }

            _logger.LogInformation($"Initializing blob storage with endpoint: {blobEndpoint}");

            // 4. Bouw de *exacte* en *volledige* URI, inclusief de SAS token
            var containerUriWithSas = new Uri($"{blobEndpoint}/{ContainerName}{sasToken}");

            // 5. Gebruik de constructor die maar één parameter (de volledige URI) nodig heeft
            //    Deze is veel slimmer en raakt niet in de war.
            _containerClient = new BlobContainerClient(containerUriWithSas);
        }

        public async Task<BvhFile> Get(Guid guid)
        {
            try
            {
                var blobClient = _containerClient.GetBlobClient(guid.ToString());

                if (!await blobClient.ExistsAsync())
                {
                    throw new BvhFileNotFoundException();
                }

                var response = await blobClient.DownloadContentAsync();
                var content = response.Value.Content.ToString();

                return BvhFileImplementation.FromFile(content);
            }
            catch (Exception ex) when (ex is not BvhFileNotFoundException)
            {
                _logger.LogError($"Error retrieving blob {guid}: {ex.Message}");
                throw;
            }
        }

        public async Task<Guid> Create(BvhFile file)
        {
            var guid = Guid.NewGuid();
            try
            {
                var blobClient = _containerClient.GetBlobClient(guid.ToString());
                var content = file.ToString();

                await using var ms = new MemoryStream(Encoding.UTF8.GetBytes(content));
                await blobClient.UploadAsync(ms, overwrite: false);

                _logger.LogInformation($"Successfully created blob {guid}");
                return guid;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating blob: {ex.Message}");
                throw;
            }
        }

        public async Task Update(Guid guid, BvhFile file)
        {
            try
            {
                var blobClient = _containerClient.GetBlobClient(guid.ToString());

                if (!await blobClient.ExistsAsync())
                {
                    throw new BvhFileNotFoundException();
                }

                var content = file.ToString();
                await using var ms = new MemoryStream(Encoding.UTF8.GetBytes(content));
                await blobClient.UploadAsync(ms, overwrite: true);

                _logger.LogInformation($"Successfully updated blob {guid}");
            }
            catch (Exception ex) when (ex is not BvhFileNotFoundException)
            {
                _logger.LogError($"Error updating blob {guid}: {ex.Message}");
                throw;
            }
        }

        public async Task Remove(Guid guid)
        {
            try
            {
                var blobClient = _containerClient.GetBlobClient(guid.ToString());
                await blobClient.DeleteAsync();

                _logger.LogInformation($"Successfully deleted blob {guid}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting blob {guid}: {ex.Message}");
                throw;
            }
        }
    }
}
