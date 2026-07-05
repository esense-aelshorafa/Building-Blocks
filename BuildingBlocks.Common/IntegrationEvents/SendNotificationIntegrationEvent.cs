using eSense.PlatformX.BuildingBlocks.Common.Enums;

namespace eSense.PlatformX.BuildingBlocks.Common.IntegrationEvents;

/// <summary>
/// Published by any module to trigger the notification pipeline.
/// <para>
/// Priority is <see langword="int"/> (not the Notification.Domain enum) so that
/// publishing modules do not need a reference to Notification.Domain.
/// </para>
/// <para>
/// Recipient emails are supplied via <see cref="Placeholders"/> using the key format
/// <c>RecipientEmail_{userId}</c> so the dispatcher can resolve them without a
/// separate property.
/// </para>
/// </summary>
public sealed class SendNotificationIntegrationEvent : IntegrationEvent
{
    public string TemplateCode { get; init; } = string.Empty;
    public List<Guid> RecipientUserIds { get; init; } = new();
    public Dictionary<string, string> Placeholders { get; init; } = new();
    public PlatformModule SourceModule { get; init; }
    public string SourceEntityType { get; init; } = string.Empty;
    public Guid? SourceEntityId { get; init; }
    public string? ActionUrl { get; init; }

    /// <summary>Maps to <c>NotificationPriority</c> in Notification.Domain.</summary>
    public int Priority { get; init; }

    /// <summary>Parameterless constructor required for deserialization.</summary>
    public SendNotificationIntegrationEvent() { }

    public SendNotificationIntegrationEvent(
        Guid tenantId,
        string templateCode,
        List<Guid> recipientUserIds,
        Dictionary<string, string> placeholders,
        PlatformModule sourceModule,
        string sourceEntityType,
        Guid? sourceEntityId,
        string? actionUrl,
        int priority,
        string? correlationId = null)
        : base(tenantId, correlationId)
    {
        TemplateCode = templateCode;
        RecipientUserIds = recipientUserIds;
        Placeholders = placeholders;
        SourceModule = sourceModule;
        SourceEntityType = sourceEntityType;
        SourceEntityId = sourceEntityId;
        ActionUrl = actionUrl;
        Priority = priority;
    }
}
