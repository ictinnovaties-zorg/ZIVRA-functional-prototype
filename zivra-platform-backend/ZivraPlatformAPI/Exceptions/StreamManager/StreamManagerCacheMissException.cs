namespace _24s1_qsd_server.Exceptions.StreamManager
{
    public class StreamManagerCacheMissException : ZivraException
    {
        public StreamManagerCacheMissException() : base("Cache miss occurred whilst attempting to retrieve an id") { }
    }
}
