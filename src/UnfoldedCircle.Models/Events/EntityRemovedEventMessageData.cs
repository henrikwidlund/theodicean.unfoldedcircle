using UnfoldedCircle.Models.Shared;

namespace UnfoldedCircle.Models.Events;

/// <summary>
/// Message data of the <c>entity_removed</c> event.
/// </summary>
public sealed record EntityRemovedEventMessageData
{
    /// <summary>
    /// Optional associated device, if the integration driver supports multiple devices.
    /// </summary>
    [JsonPropertyName("device_id")]
    public string? DeviceId { get; init; }

    /// <summary>
    /// Entity type.
    /// </summary>
    [JsonPropertyName("entity_type")]
    public required EntityType EntityType { get; init; }

    /// <summary>
    /// Unique entity identifier.
    /// </summary>
    [JsonPropertyName("entity_id")]
    public required string EntityId { get; init; }
}
