namespace ZivraPlatformAPI.Attributes
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class IncludeInZGDS : Attribute
    {
        public string Version { get; }

        public IncludeInZGDS(string version = "1.0")
        {
            Version = version;
        }
    }
}
