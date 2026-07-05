namespace eSense.PlatformX.BuildingBlocks.Common.IntegrationEvents;

/// <summary>
/// Integration event published by all PlatformX modules when an auditable action occurs.
/// Consumed by the AuditTrail worker to persist audit entries.
/// </summary>
public class AuditableActionEvent : IntegrationEvent
{
    public Guid? UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string? EntityName { get; set; }
    public string Module { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? Description { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public List<string>? ChangedProperties { get; set; }
    public Dictionary<string, string>? AdditionalData { get; set; }

    public AuditableActionEvent() { }

    public AuditableActionEvent(
        Guid tenantId,
        Guid? userId,
        string userName,
        string action,
        string entityType,
        string entityId,
        string module,
        string? correlationId = null,
        string? entityName = null,
        string? ipAddress = null,
        string? userAgent = null,
        string? description = null,
        string? oldValues = null,
        string? newValues = null,
        List<string>? changedProperties = null,
        Dictionary<string, string>? additionalData = null)
        : base(tenantId, correlationId)
    {
        UserId = userId;
        UserName = userName;
        Action = action;
        EntityType = entityType;
        EntityId = entityId;
        Module = module;
        EntityName = entityName;
        IpAddress = ipAddress;
        UserAgent = userAgent;
        Description = description;
        OldValues = oldValues;
        NewValues = newValues;
        ChangedProperties = changedProperties;
        AdditionalData = additionalData;
    }
}
