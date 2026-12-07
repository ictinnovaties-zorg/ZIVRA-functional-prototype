public sealed record GetPatientsQueryRequestV1
{
    public string? Search { get; init; }
    public string? SortOrder { get; init; }
    public string? SortBy { get; init; }

}
