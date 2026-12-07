// Models/DTO/PatientFilterDto.cs
namespace ZivraPlatformAPI.Models.DTO.User
{
    public class PatientFilterDTO
    {
        public string? Search { get; set; }
        public string? SortBy { get; set; }
        public string? SortOrder { get; set; }
    }
}
