using System.ComponentModel.DataAnnotations;

namespace ZivraPlatformAPI.Models.Entity
{
    public class AffectedSideDefinition
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Side { get; set; } = string.Empty;
    }
}
