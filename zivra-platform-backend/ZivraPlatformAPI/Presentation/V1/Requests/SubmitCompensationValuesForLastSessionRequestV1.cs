using System.ComponentModel.DataAnnotations;

namespace ZivraPlatformAPI.Presentation.V1.Requests
{
    /// <summary>
    /// Request sent when a  game session concludes, specifically for reporting compensation movements observed during the session.
    /// </summary>
    public sealed record SubmitCompensationValuesForLastSessionRequestV1
    {

        /// <summary>A list of compensation moments observed during the game session, including details about the body part involved, type of compensation, and any relevant notes.</summary>
        [Required]
        public List<CompensationValueV1> CompensationValues { get; set; }
    }
}


/// <summary>
/// Represents a single compensation moment observed during a session, including the time frame of the compensation, the body part involved, the type of compensation, and any additional notes for context.
/// </summary>
public class CompensationValueV1
    {
        /// <summary>
        /// The UTC time when the compensation moment starts. This indicates the beginning of the observed compensation during the game session.
        /// </summary>
        /// <example>2023-10-01T11:45:00Z</example>
        [Required]
        public required DateTime StartDateTime { get; set; }
        /// <summary>
        /// The UTC time when the compensation moment ends. This indicates the conclusion of the observed compensation during the game session.
        /// </summary>
        /// <example>2023-10-01T11:50:00Z</example>
        [Required]
        public required DateTime EndDateTime { get; set; }

        /// <summary>
        /// the specific body part involved in the compensation moment. Currently only supports "left shoulder" and "right shoulder".
        /// </summary>
        /// <example>left shoulder</example>
        public required string BodyPart { get; set; }

        /// <summary>
        /// The type of compensation observed during the session, currently only supports "shoulder elevation".
        /// </summary>
        /// <example>shoulder elevation</example>
        [Required]
        public required string CompensationType { get; set; }

        /// <summary>
        /// Additional notes providing context or details about the compensation moment.
        /// </summary>
        [MaxLength(1000)]
        public string? Note { get; set; }

    }
