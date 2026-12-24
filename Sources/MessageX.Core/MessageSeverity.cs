namespace MessageX.Core;

/// <summary>Provider-neutral severity of a <see cref="MessageCard"/>.</summary>
public enum MessageSeverity {
    /// <summary>No severity styling.</summary>
    None,
    /// <summary>Informational message.</summary>
    Information,
    /// <summary>An operation succeeded.</summary>
    Success,
    /// <summary>Something needs attention soon.</summary>
    Warning,
    /// <summary>An operation failed.</summary>
    Error,
    /// <summary>Something needs attention now.</summary>
    Critical,
    /// <summary>An earlier problem is over.</summary>
    Resolved
}
