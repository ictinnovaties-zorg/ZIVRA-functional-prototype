
using ZivraPlatformAPI.Models.BVH;

namespace ZivraPlatformAPI.Interfaces.Stream
{
    public interface IStreamProvider
    {
        void SendFrame(BvhReceiveClientData clientData);
    }
}
