
using Microsoft.EntityFrameworkCore;
using System.Text;
using ZivraPlatformAPI.Interfaces.Repositories;
using ZivraPlatformAPI.Models.BVH;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Repositories;

namespace ZivraPlatformAPI.Services
{
    public class BvhFileStorageService : IBvhFileStorageService
    {
        private readonly IBvhFileBlobStorageRepo _bvhFileBlobStorageRepo;
        private readonly ILogger _logger;
        private readonly ApplicationDbContext _dbContext;

        public BvhFileStorageService(IBvhFileBlobStorageRepo bvhFileBlobStorageRepo, ILogger<BvhFileStorageService> logger, ApplicationDbContext dbContext)
        {
            _bvhFileBlobStorageRepo = bvhFileBlobStorageRepo;
            _dbContext = dbContext;
            _logger = logger;
        }

        public IEnumerable<BvhFile> GetAll()
        {
            return []; // Should not be possible to do
        }

        public BvhFile GetSingle(Guid id)
        {
            return _bvhFileBlobStorageRepo.Get(id).Result;
        }

        public Guid Create(BvhFile bvhFileHeaderPortion)
        {
            Guid guid = _bvhFileBlobStorageRepo.Create(bvhFileHeaderPortion).Result;

            return guid;
        }

        public void Update(Guid id, BvhFile newBvhFile)
        {
            BvhFile bvhFile2 = newBvhFile;
            _bvhFileBlobStorageRepo.Update(id, bvhFile2).Wait();
        }

        public void Delete(Guid id)
        {
            _bvhFileBlobStorageRepo.Remove(id).Wait();
            // TODO: _bvhDataService.RemoveWithGuid(guid);
        }

    }
}
