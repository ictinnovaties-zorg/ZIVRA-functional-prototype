using _24s1_qsd_server.Exceptions.BvhFile;
using _24s1_qsd_server.Exceptions.StreamManager;
using System.Timers;
using System.Linq;
using ZivraPlatformAPI.Interfaces.Stream;
using ZivraPlatformAPI.Interfaces.Repositories;
using System.Globalization;
using ZivraPlatformAPI.Models.BVH;

public class StreamManagerService : IStreamManagerService
{
    private IStreamManagerCacheService _cacheService;
    private IBvhFileStorageService _bvhFileRepo;

    private System.Timers.Timer _timer;
    private ILogger _logger;

    public StreamManagerService(IBvhFileStorageService bvhFileRepo, ILogger<StreamManagerService> logger, IStreamManagerCacheService cacheService)
    {
        _cacheService = cacheService;
        _bvhFileRepo = bvhFileRepo;
        _logger = logger;

        _timer = new(10_000); // 10 seconds
        _timer.Elapsed += ElapsedEventHandler;
        _timer.Enabled = true;
    }

    public void ElapsedEventHandler(object? source, ElapsedEventArgs e)
    {
        _cacheService.FlushCache((id, file) =>
        {
            _bvhFileRepo.Update(id, file);
        });
    }

    public void SendFrame(BvhReceiveClientData clientData)
    {
        Guid id = clientData.Id;
        BvhFile file;
        try
        {
            file = _cacheService.Get(id);
        }
        catch (StreamManagerCacheMissException)
        {
            try
            {
                file = _bvhFileRepo.GetSingle(id);
            }
            catch (BvhFileNotFoundException)
            {
                _logger.LogError($"WS connection attempted to send frames of a BVH file not found in the database, ID: {id}");
                return;
            }
        }
        
        string stringifiedFrame = string.Join(' ', clientData.Frame.Data.Select(d => d.ToString(CultureInfo.InvariantCulture)));
        file!.AddFrame(stringifiedFrame);
        
        _cacheService.Set(id, file);
    }
}
