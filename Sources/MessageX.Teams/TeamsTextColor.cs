namespace MessageX.Teams;

/// <summary>Text color in an Adaptive Card. Teams picks the shade for the current theme.</summary>
public enum TeamsTextColor {
    /// <summary>Normal text color.</summary>
    Default,

    /// <summary>Dark text.</summary>
    Dark,

    /// <summary>Light text.</summary>
    Light,

    /// <summary>Accent color, usually blue.</summary>
    Accent,

    /// <summary>Positive, usually green.</summary>
    Good,

    /// <summary>Warning, usually yellow.</summary>
    Warning,

    /// <summary>Problem, usually red.</summary>
    Attention
}
