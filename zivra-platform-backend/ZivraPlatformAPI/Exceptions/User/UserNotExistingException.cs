namespace _24s1_qsd_server.Exceptions.User
{
    public class UserNotExistingException : ZivraException
    {
        public UserNotExistingException() : base("User ID doesn't exist in database") { }
    }
}
