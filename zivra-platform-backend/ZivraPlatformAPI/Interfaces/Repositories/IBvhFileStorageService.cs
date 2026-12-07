using ZivraPlatformAPI.Models.BVH;

namespace ZivraPlatformAPI.Interfaces.Repositories
{
    public interface IBvhFileStorageService
    {
        public IEnumerable<BvhFile> GetAll();
        public BvhFile GetSingle(Guid id);
        public Guid Create(BvhFile bvhFile);
        public void Update(Guid id, BvhFile newBvhFile);
        public void Delete(Guid guid);
    }
}
