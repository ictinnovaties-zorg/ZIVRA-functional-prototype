namespace _24s1_qsd_server.Exceptions.BvhFile
{
    public class BvhFileBadHeaderException : ZivraException {
        public BvhFileBadHeaderException() : base("The given BVH header was not valid") { }
    }

}
