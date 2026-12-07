namespace ZivraPlatformAPI.Presentation.V1.Requests;

public sealed record MetricDefinitionRequestV1
{
public string Name { get; set; }
public MetricTypeV1 Type { get; set; }
}
