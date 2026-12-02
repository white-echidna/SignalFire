using UnityEngine;

namespace ModSettings.Ui.Styles;

/// <summary>
/// Represents the visual template for scrollbars.
/// </summary>
internal sealed record ScrollbarStyle(
    GameObject? Prefab,
    float MarginLeftFromDescription
)
{
    /// <summary>
    /// The default scrollbar style.
    /// </summary>
    public static readonly ScrollbarStyle Default = new(
        Prefab: null,
        MarginLeftFromDescription: 48f
    );
}
