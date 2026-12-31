using UnfoldedCircle.Models.Sync;

namespace UnfoldedCircle.Models.Events;

/// <summary>
/// <c>entity_available</c> event: a new entity is available, or the definition of an available entity has changed.
/// The message data is the complete entity definition, the same as one item of the <c>available_entities</c> response.
/// </summary>
/// <remarks>
/// If the entity is configured, the Remote updates its <c>device_class</c>, <c>features</c> and <c>options</c>.
/// Requires a Remote that supports the <c>webview</c> entity type. An older Remote ignores the event.
/// </remarks>
public sealed record EntityAvailableEvent : CommonEventRequired<AvailableEntity>;
