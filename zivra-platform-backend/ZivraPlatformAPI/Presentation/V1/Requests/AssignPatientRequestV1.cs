using System.ComponentModel.DataAnnotations;

namespace ZivraPlatformAPI.Presentation.V1.Requests
{
    public sealed record  class AssignPatientRequestV1
    {
        public string Email { get; set; }
    }
}
