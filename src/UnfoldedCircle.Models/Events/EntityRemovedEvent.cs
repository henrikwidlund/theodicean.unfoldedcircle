namespace UnfoldedCircle.Models.Events;

/// <summary>
/// <c>entity_removed</c> event: an entity was removed and is no longer available.
/// </summary>
/// <remarks>
/// A configured entity is not deleted: its state becomes <c>UNAVAILABLE</c>.
/// Requires a Remote that supports the <c>webview</c> entity type. An older Remote ignores the event.
/// </remarks>
public sealed record EntityRemovedEvent : CommonEventRequired<EntityRemovedEventMessageData>;
