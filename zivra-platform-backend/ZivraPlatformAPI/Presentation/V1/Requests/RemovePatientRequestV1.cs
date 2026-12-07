using System.ComponentModel.DataAnnotations;

namespace ZivraPlatformAPI.Presentation.V1.Requests
{
    public sealed record  class UnAssignPatientRequestV1
    {
            public string PatientId { get; set; }
    }
}
