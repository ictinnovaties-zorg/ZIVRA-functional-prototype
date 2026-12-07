using System.ComponentModel.DataAnnotations;

namespace ZivraPlatformAPI.Models.Entity
{
    public class CompensationTypeDefinition
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Type { get; set; } = string.Empty;

    }
}
