using UnityEngine;

namespace ModSettings.Ui.Styles.Primitives;

/// <summary>
/// Represents the configuration snapshot of an NGUI <see cref="Il2Cpp.UIAnchor"/>.
/// </summary>
internal readonly record struct AnchorStyle(
    // Side or corner to anchor to.
    Il2Cpp.UIAnchor.Side Side,
    // Relative offset value, if any.
    Vector2 RelativeOffset,
    // Pixel offset value, if any.
    Vector2 PixelOffset
)
{
    /// <summary>
    /// Creates an anchor style snapshot from an existing NGUI <see cref="Il2Cpp.UIAnchor"/>.
    /// </summary>
    public static AnchorStyle From(Il2Cpp.UIAnchor source) => new(
        Side: source.side,
        RelativeOffset: source.relativeOffset,
        PixelOffset: source.pixelOffset
    );

    /// <summary>
    /// Applies this anchor configuration to a target <see cref="Il2Cpp.UIAnchor"/>.
    /// </summary>
    public void ApplyTo(Il2Cpp.UIAnchor target)
    {
        target.side = Side;
        target.relativeOffset = RelativeOffset;
        target.pixelOffset = PixelOffset;
    }
}
