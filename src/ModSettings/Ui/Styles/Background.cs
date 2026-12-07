using UnityEngine;

using ModSettings.Ui.Styles.Primitives;

namespace ModSettings.Ui.Styles;

/// <summary>
/// Describes how a background layer is positioned on the screen.
/// </summary>
internal abstract record LayerPlacement
{
    private LayerPlacement() { }

    public sealed record Anchored(RectAnchorStyle Anchors) : LayerPlacement;
    public sealed record Direct(Vector3 LocalPosition) : LayerPlacement;

    public static LayerPlacement Fullscreen(Vector2Int bleed = default) =>
        new Anchored(RectAnchorStyle.Fill(bleed));

    public void ApplyTo(
        Il2Cpp.UISprite sprite,
        Transform anchorTarget
    )
    {
        switch (this)
        {
            case Anchored anchored:
                anchored.Anchors.ApplyTo(sprite, anchorTarget);
                break;

            case Direct direct:
                sprite.transform.localPosition = direct.LocalPosition;
                break;

            default:
                throw new InvalidOperationException(
                    $"Unsupported layer placement: {GetType().Name}"
                );
        }
    }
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
