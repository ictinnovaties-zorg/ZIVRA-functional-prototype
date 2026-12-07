using System.ComponentModel.DataAnnotations;

namespace ZivraPlatformAPI.Presentation.V1.Responses
{
    public sealed record class GetVideoUrlResponseV1
    {
        /// <summary>The URL of the video.</summary>
        [Url]
        public string Url { get; set; }
    }
}
