namespace DarkKitchen.Domain.Enums;

/// <summary>
/// Defines the actions that can be performed on an audited entity.
/// </summary>
public enum AuditAction
{
    /// <summary>
    /// The entity was created.
    /// </summary>
    Create,

    /// <summary>
    /// The entity was updated.
    /// </summary>
    Update,

    /// <summary>
    /// The entity was deleted.
    /// </summary>
    Delete,
}
