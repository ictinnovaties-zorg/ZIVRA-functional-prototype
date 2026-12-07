namespace _24s1_qsd_server.Exceptions
{
    public abstract class ZivraException : Exception
    {
        protected ZivraException(string message) : base(message) { }
        protected ZivraException(string message, Exception innerException) : base(message, innerException) { }
    }
}
