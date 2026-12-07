using System.ComponentModel.DataAnnotations;

namespace ZivraPlatformAPI.Models.Entity
{
    public class Session
    {
        public int Id { get; set; }
        [Required]
        public required User Patient { get; set; }
        [Required]
        public required User Therapist { get; set; }
        [Required]
        public required Game Game { get; set; }
        [Required]
        public required DateTime SessionStart { get; set; }
        public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
        public string? Category { get; set; }
        public string? Code { get; set; }
        public string? Device { get; set; }
        public string? BodySite { get; set; }


        public DateTime? GetEndTime()
        {
            if (!Exercises.Any())
                return null;

            if (Exercises.Any(e => e.EndDateTime == null))
                return null;

            return Exercises.Max(e => e.EndDateTime);
        }

        public bool IsCompleted() => GetEndTime() != null;
    }
}
