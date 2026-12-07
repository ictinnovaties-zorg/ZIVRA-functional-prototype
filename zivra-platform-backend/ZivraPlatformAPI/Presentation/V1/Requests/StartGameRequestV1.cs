using System.ComponentModel.DataAnnotations;

namespace ZivraPlatformAPI.Presentation.V1.Requests
{
    /// <summary>
    /// Configuration used to initialize a game session.
    /// If the Game ID is new, these details are used to create a 'Pending' game record.
    /// </summary>
    public class StartGameRequestV1
    {
        /// <summary>The unique identifier for the game.</summary>
        /// <example>101</example>
        public int gameid { get; set; }

        /// <summary>The clinical category of the game.</summary>
        [MaxLength(50)]
        public string? Category { get; set; }

        [MaxLength(50)]
        public string? Code { get; set; }

        /// <summary>Hardware device used for tracking (e.g., 'Kinect', 'Oculus', 'Meta Quest 3').</summary>
        /// <example>Meta Quest 3</example>
        [MaxLength(50)]
        public string? Device { get; set; }

        /// <summary>The specific body part being exercised.</summary>
        /// <example>Right Shoulder</example>
        [MaxLength(50)]
        public string? BodySite { get; set; }


        /// <summary>Display name of the game for the ZIVRA dashboard.</summary>
        /// <example>Balloon Burst</example>
        [MaxLength(255)]
        public string? GameName { get; set; }

        /// <summary>The developer responsible for the game.</summary>
        /// <example>Windesheim</example>
        [MaxLength(255)]
        public string? Publisher { get; set; }
        public string? LowReferenceValue { get; set; }
        public string? LowReferenceValueUnit { get; set; }
        public string? HighReferenceValue { get; set; }
        public string? HighReferenceValueUnit { get; set; }

        /// <summary>The list of specific game metric definitions this game will report at the end of the session.</summary>
        public List<MetricDefinitionRequestV1> MetricDefinitions { get; set; } = new List<MetricDefinitionRequestV1>();
        /// <summary>The list of bones used in the BVH mapped to the internal names used in the ZIVRA platform.</summary>
        /// <remarks>The 'InGameBoneName' should match the bone names used in the BVH file, while 'StandardizedBoneName' should follow the ZIVRA naming convention for easier analysis.</remarks>
        public List<TrackedBoneRequestV1> TrackedBones { get; set; } = new List<TrackedBoneRequestV1>();

    }
}
