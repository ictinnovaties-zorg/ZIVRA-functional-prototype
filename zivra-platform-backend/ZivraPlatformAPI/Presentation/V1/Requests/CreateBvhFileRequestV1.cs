namespace ZivraPlatformAPI.Presentation.V1.Requests
{
    public sealed record CreateBvhFileRequestV1
    {
        /// <summary>The full BVH hierarchy string starting with 'HIERARCHY'.</summary>
        /// <example>HIERARCHY\nROOT Hips\n{...</example>
        public required string BvhFileHeader { get; set; }
        /// <summary>Sampling rate (e.g., 0.011 for 90fps).</summary>
        /// <example>0.011111</example>
        public required string FrameTime { get; set; }
        /// <summary>The ID of the exercise session this motion data belongs to.</summary>
        /// <example>3fa85f64-5717-4562-b3fc-2c963f66afa6</example>
        public required int ExerciseId { get; set; }

    }
}
