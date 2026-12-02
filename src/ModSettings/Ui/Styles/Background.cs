using UnityEngine;

using ModSettings.Ui.Styles.Primitives;

namespace ModSettings.Ui.Styles;

/// <summary>
/// Describes how a background layer is positioned on the screen.
/// </summary>
internal abstract record LayerPlacement
{
    public sealed record Fullscreen(Vector2Int Bleed = default) : LayerPlacement;
    public sealed record Anchored(RectAnchorStyle Anchors) : LayerPlacement;
    public sealed record Direct(Vector3 LocalPosition) : LayerPlacement;
}

/// <summary>
/// Represents a single background layer: a sprite, its scale, and its placement.
/// </summary>
internal sealed record BackgroundLayer(
    SpriteStyle Sprite,
    Vector3 LocalScale,
    LayerPlacement Placement
);

/// <summary>
/// Describes a layered background of an interface.
/// </summary>
internal sealed record BackgroundStyle(
    IReadOnlyList<BackgroundLayer> Layers
)
{
    /// <summary>
    /// A default background with no layers.
    /// </summary>
    public static readonly BackgroundStyle Default = new([]);
}
