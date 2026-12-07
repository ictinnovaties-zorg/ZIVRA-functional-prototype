using System.ComponentModel.DataAnnotations;

namespace ZivraPlatformAPI.Models.DTO.User
{
    public class UpdateUserDTO
    {
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; }
    }
}
