namespace ZivraPlatformAPI.Models.DTO
{
    public class CreateBvhFileDTO
    {
        public required string BvhFileHeader { get; set; }
        public required string FrameTime { get; set; }
        public required int ExerciseId { get; set; }

    }
}
