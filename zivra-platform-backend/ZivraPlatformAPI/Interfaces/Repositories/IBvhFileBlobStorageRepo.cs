using ZivraPlatformAPI.Models.BVH;
using ZivraPlatformAPI.Models.Entity;

namespace ZivraPlatformAPI.Interfaces.Repositories;

public interface IBvhFileBlobStorageRepo
{
    Task<BvhFile> Get(Guid guid);
    Task<Guid> Create(BvhFile file);
    Task Update(Guid guid, BvhFile file);
    Task Remove(Guid guid);
}
