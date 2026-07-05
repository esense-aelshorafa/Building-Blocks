namespace eSense.PlatformX.BuildingBlocks.Common.Enums;

/// <summary>
/// Defines all modules and platform services in the PlatformX ecosystem.
/// Used for type-safe module identification in integration events, domain entities, and configuration.
/// </summary>
public enum PlatformModule
{
    /// <summary>
    /// Identity and authentication service
    /// </summary>
    Identity = 0,

    /// <summary>
    /// Task management module
    /// </summary>
    Tasks = 1,

    /// <summary>
    /// Time tracking module
    /// </summary>
    Timelly = 2,

    /// <summary>
    /// Mint module
    /// </summary>
    Mint = 3,

    /// <summary>
    /// Correspondence management module
    /// </summary>
    Correspondence = 4,

    /// <summary>
    /// Committees management module
    /// </summary>
    Committees = 5,

    /// <summary>
    /// Feedback management module
    /// </summary>
    Feedback = 6,

    /// <summary>
    /// Workflow orchestration service
    /// </summary>
    Workflow = 7,

    /// <summary>
    /// Notification delivery service
    /// </summary>
    Notification = 8,

    /// <summary>
    /// Audit trail and compliance service
    /// </summary>
    AuditTrail = 9,

    /// <summary>
    /// File storage and management service
    /// </summary>
    Files = 10
}
