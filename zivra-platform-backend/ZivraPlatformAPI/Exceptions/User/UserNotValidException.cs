
namespace _24s1_qsd_server.Exceptions.User
{
    public class UserNotValidException : ZivraException
    {
        public UserNotValidException() : base("Empty values are not allowed.") { }
    }
}
