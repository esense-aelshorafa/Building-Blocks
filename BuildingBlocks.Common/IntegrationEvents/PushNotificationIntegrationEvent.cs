namespace eSense.PlatformX.BuildingBlocks.Common.IntegrationEvents;

/// <summary>
/// Published by the Notification Worker after a notification has been persisted and
/// all channels processed. The Notification API subscribes to this event on its own
/// queue and pushes the payload to connected SignalR clients.
/// </summary>
public sealed class PushNotificationIntegrationEvent : IntegrationEvent
{
    public Guid NotificationId { get; init; }
    public List<Guid> RecipientUserIds { get; init; } = new();
    public string TitleEn { get; init; } = string.Empty;
    public string TitleAr { get; init; } = string.Empty;
    public string BodyEn { get; init; } = string.Empty;
    public string BodyAr { get; init; } = string.Empty;
    public string Priority { get; init; } = string.Empty;
    public string SourceModule { get; init; } = string.Empty;
    public string SourceEntityType { get; init; } = string.Empty;
    public Guid? SourceEntityId { get; init; }
    public string? ActionUrl { get; init; }
    public DateTimeOffset NotificationCreatedAt { get; init; }

    /// <summary>Parameterless constructor required for deserialization.</summary>
    public PushNotificationIntegrationEvent() { }

    public PushNotificationIntegrationEvent(
        Guid tenantId,
        Guid notificationId,
        List<Guid> recipientUserIds,
        string titleEn,
        string titleAr,
        string bodyEn,
        string bodyAr,
        string priority,
        string sourceModule,
        string sourceEntityType,
        Guid? sourceEntityId,
        string? actionUrl,
        DateTimeOffset notificationCreatedAt)
        : base(tenantId)
    {
        NotificationId = notificationId;
        RecipientUserIds = recipientUserIds;
        TitleEn = titleEn;
        TitleAr = titleAr;
        BodyEn = bodyEn;
        BodyAr = bodyAr;
        Priority = priority;
        SourceModule = sourceModule;
        SourceEntityType = sourceEntityType;
        SourceEntityId = sourceEntityId;
        ActionUrl = actionUrl;
        NotificationCreatedAt = notificationCreatedAt;
    }
}
