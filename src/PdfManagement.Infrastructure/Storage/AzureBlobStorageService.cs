using System;
using System.IO;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using Microsoft.Extensions.Configuration;
using PdfManagement.Application.Common.Interfaces;

namespace PdfManagement.Infrastructure.Storage
{
    public class AzureBlobStorageService : IFileStorageService
    {
        private readonly BlobServiceClient _blobServiceClient;
        private readonly string _containerName;

        public AzureBlobStorageService(IConfiguration configuration)
        {
            var connectionString = configuration["FileStorage:AzureBlobConnectionString"];
            _containerName = configuration["FileStorage:ContainerName"] ?? "pdfs";
            
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Azure Blob Storage connection string is not configured");
            }

            _blobServiceClient = new BlobServiceClient(connectionString);
        }

        public async Task<string> SaveFileAsync(byte[] fileData, string fileName, string workspaceId)
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            await containerClient.CreateIfNotExistsAsync();

            var blobName = $"{workspaceId}/{Guid.NewGuid()}_{fileName}";
            var blobClient = containerClient.GetBlobClient(blobName);

            using var stream = new MemoryStream(fileData);
            await blobClient.UploadAsync(stream, overwrite: true);

            return blobName; // Return blob name as the file path
        }

        public async Task<byte[]> GetFileAsync(string filePath)
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            var blobClient = containerClient.GetBlobClient(filePath);

            if (!await blobClient.ExistsAsync())
            {
                throw new FileNotFoundException("Blob not found", filePath);
            }

            using var memoryStream = new MemoryStream();
            await blobClient.DownloadToAsync(memoryStream);
            return memoryStream.ToArray();
        }

        public async Task DeleteFileAsync(string filePath)
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            var blobClient = containerClient.GetBlobClient(filePath);

            await blobClient.DeleteIfExistsAsync();
        }

        public async Task<bool> FileExistsAsync(string filePath)
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            var blobClient = containerClient.GetBlobClient(filePath);

            return await blobClient.ExistsAsync();
        }
    }
}
