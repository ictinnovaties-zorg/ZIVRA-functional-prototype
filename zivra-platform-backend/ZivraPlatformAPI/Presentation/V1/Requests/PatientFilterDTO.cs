// Models/DTO/PatientFilterDto.cs
namespace ZivraPlatformAPI.Presentation.V1.Requests
{
    public class PatientFilterRequest
    {
        public string? Search { get; set; }
        public string? SortBy { get; set; }
        public string? SortOrder { get; set; }
    }
}
