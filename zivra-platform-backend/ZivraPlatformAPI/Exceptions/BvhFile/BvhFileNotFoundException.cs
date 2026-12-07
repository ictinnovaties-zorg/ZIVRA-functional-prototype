namespace _24s1_qsd_server.Exceptions.BvhFile
{
    public class BvhFileNotFoundException : ZivraException {
        public BvhFileNotFoundException(): base("The BVH file was not found in the database") { }
    }
}
