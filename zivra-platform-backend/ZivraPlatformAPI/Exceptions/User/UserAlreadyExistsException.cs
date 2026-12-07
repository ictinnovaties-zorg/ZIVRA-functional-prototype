namespace _24s1_qsd_server.Exceptions.User
{
    public class UserAlreadyExistsException : ZivraException
    {
        public UserAlreadyExistsException() : base("User already exists") { }
    }
}
