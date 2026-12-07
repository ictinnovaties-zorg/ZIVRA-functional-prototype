using System.ComponentModel.DataAnnotations;

namespace ZivraPlatformAPI.Presentation.V1.Requests;

/// <summary>
/// A single game metric value representing a specific metric.
/// </summary>
public sealed record GameMetricValueV1
{
    /// <summary>The name of the metric (must match one of the game's defined metrics).</summary>
    /// <example>Total Hits</example>
    /// <remarks>This should correspond to a MetricName defined in the StartGameRequest's MetricDefinitions.</remarks>
    [Required]
    public string MetricName { get; set; }

    /// <summary>The value recorded for this metric.</summary>
    /// <example>42</example>
    /// <remarks>The format of this value should align with the MetricType defined for this metric in the StartGameRequest (e.g., numeric, time, percentage).</remarks>
    [Required]
    public string MetricValue { get; set; }
}
