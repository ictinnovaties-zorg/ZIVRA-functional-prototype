using System.Timers;
using System.Linq;
using ZivraPlatformAPI.Interfaces.Stream;
using _24s1_qsd_server.Exceptions.StreamManager;
using ZivraPlatformAPI.Models.BVH;

public class StreamManagerCacheService : IStreamManagerCacheService
{
    protected Dictionary<Guid, BvhFile> cache = new();
    protected HashSet<Guid> cacheMutations = new();
    protected HashSet<Guid> cacheAccesses = new();
    protected object cacheMutationsMutex = new();
    protected object cacheAccessesMutex = new();

    public BvhFile Get(Guid id)
    {
        if (cache.TryGetValue(id, out BvhFile? fileCache))
        {
            lock (cacheAccessesMutex)
            {
                cacheAccesses.Add(id);
            }

            return fileCache;
        }

        throw new StreamManagerCacheMissException();
    }

    public void Set(Guid id, BvhFile file)
    {
        lock (cacheMutationsMutex)
        {
            cacheMutations.Add(id);
        }

        cache[id] = file;
    }

    public void FlushCache(Action<Guid, BvhFile> mutatedWorkerFn)
    {
        List<Guid> mutations;
        List<Guid> accesses;
        lock (cacheAccessesMutex)
        {
            accesses = cacheAccesses.ToList();
            cacheAccesses.Clear();
        }

        lock (cacheMutationsMutex)
        {
            mutations = cacheMutations.ToList();
            cacheMutations.Clear();

            List<Guid> unchanged = cache.Keys.Except(mutations).Except(accesses).ToList();
            unchanged.ForEach(id => cache.Remove(id));
        }

        mutations.ForEach(mutationId => mutatedWorkerFn(mutationId, cache[mutationId]));
    }
}
