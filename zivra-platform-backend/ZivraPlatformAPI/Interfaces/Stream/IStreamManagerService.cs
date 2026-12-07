using ZivraPlatformAPI.Models.BVH;

public interface IStreamManagerService
{
    void SendFrame(BvhReceiveClientData clientData);
}
