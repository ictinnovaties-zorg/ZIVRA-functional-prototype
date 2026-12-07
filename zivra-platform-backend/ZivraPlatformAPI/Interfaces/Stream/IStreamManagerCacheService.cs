using System.Reflection.PortableExecutable;
using System.Text.RegularExpressions;
using ZivraPlatformAPI.Models.BVH;

namespace ZivraPlatformAPI.Interfaces.Stream
{
    public interface IStreamManagerCacheService
    {
        public BvhFile Get(Guid id);
        public void Set(Guid id, BvhFile file);

        public void FlushCache(Action<Guid, BvhFile> mutatedWorkerFn);
    }
}
