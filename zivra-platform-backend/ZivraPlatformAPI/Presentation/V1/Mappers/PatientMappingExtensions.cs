using ZivraPlatformAPI.Models.DTO.User;

public static class PatientMappingExtensions
{
    public static PatientFilterDTO ToDTO(this GetPatientsQueryRequestV1 query)
    {
        return new PatientFilterDTO
        {
            Search = query.Search,
            SortBy = query.SortBy,
            SortOrder = query.SortOrder
        };
    }
}
