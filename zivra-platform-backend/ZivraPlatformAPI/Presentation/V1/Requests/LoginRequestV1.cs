using System.ComponentModel.DataAnnotations;

namespace ZivraPlatformAPI.Presentation.V1.Requests
{
    public class LoginRequestV1
    {
        [EmailAddress]
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
