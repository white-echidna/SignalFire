using UnityEngine;

namespace ModSettings.Ui.Styles.Primitives;

/// <summary>
/// Represents the configuration snapshot of an NGUI <see cref="Il2Cpp.UIAnchor"/>.
/// </summary>
internal readonly record struct AnchorStyle(
    Il2Cpp.UIAnchor.Side Side,
    Vector2 RelativeOffset,
    Vector2 PixelOffset
)
{
    /// <summary>
    /// The default anchor style matching vanilla settings tab container.
    /// </summary>
    public static readonly AnchorStyle Default = new(
        Side: Il2Cpp.UIAnchor.Side.TopLeft,
        RelativeOffset: new Vector2(0.13f, -0.256f),
        PixelOffset: Vector2.zero
    );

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

/// <summary>
/// Represents a single anchor point (relative and absolute offset) of an NGUI <see cref="Il2Cpp.UIRect"/>.
/// </summary>
internal readonly record struct RectAnchorPoint(
    float Relative,
    int Absolute
)
{
    public static RectAnchorPoint From(Il2Cpp.UIRect.AnchorPoint source) => new(
        Relative: source.relative,
        Absolute: source.absolute
    );

    public void ApplyTo(Il2Cpp.UIRect.AnchorPoint target, Transform? anchorTarget)
    {
        target.target = anchorTarget;
        target.Set(Relative, Absolute);
    }
}

/// <summary>
/// Represents the 4-side anchor snapshot of an NGUI <see cref="Il2Cpp.UIRect"/>.
/// </summary>
internal sealed record RectAnchorStyle(
    RectAnchorPoint Left,
    RectAnchorPoint Right,
    RectAnchorPoint Bottom,
    RectAnchorPoint Top,
    Il2Cpp.UIRect.AnchorUpdate UpdateMode
)
{
    /// <summary>
    /// Reads the 4-side anchor configuration.
    /// </summary>
    public static RectAnchorStyle? TryFrom(Il2Cpp.UIRect source)
    {
        if (!source.isAnchored)
        {
            return null;
        }

        return new RectAnchorStyle(
            Left: RectAnchorPoint.From(source.leftAnchor),
            Right: RectAnchorPoint.From(source.rightAnchor),
            Bottom: RectAnchorPoint.From(source.bottomAnchor),
            Top: RectAnchorPoint.From(source.topAnchor),
            UpdateMode: source.updateAnchors
        );
    }

    /// <summary>
    /// Applies the 4-side anchor configuration to a target widget against the specified transform.
    /// </summary>
    public void ApplyTo(Il2Cpp.UIWidget target, Transform anchorTarget)
    {
        Left.ApplyTo(target.leftAnchor, anchorTarget);
        Right.ApplyTo(target.rightAnchor, anchorTarget);
        Bottom.ApplyTo(target.bottomAnchor, anchorTarget);
        Top.ApplyTo(target.topAnchor, anchorTarget);

        target.updateAnchors = UpdateMode;
        target.ResetAndUpdateAnchors();
    }
}
