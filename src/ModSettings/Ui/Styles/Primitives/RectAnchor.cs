using UnityEngine;

namespace ModSettings.Ui.Styles.Primitives;

/// <summary>
/// Represents a single anchor point of an NGUI <see cref="Il2Cpp.UIRect.AnchorPoint"/>.
/// </summary>
internal readonly record struct RectAnchorPoint(
    float Relative,
    int Absolute
)
{
    public static RectAnchorPoint? TryFrom(Il2Cpp.UIRect.AnchorPoint source)
    {
        if (source.target == null)
        {
            return null;
        }

        return new RectAnchorPoint(
            Relative: source.relative,
            Absolute: source.absolute
        );
    }

    public void ApplyTo(Il2Cpp.UIRect.AnchorPoint target, Transform anchorTarget)
    {
        target.target = anchorTarget;
        target.Set(Relative, Absolute);
    }
}

/// <summary>
/// Represents the 4-side anchor snapshot of an NGUI <see cref="Il2Cpp.UIRect"/>.
/// </summary>
internal sealed record RectAnchorStyle(
    // Left side anchor.
    RectAnchorPoint? Left,
    // Right side anchor.
    RectAnchorPoint? Right,
    // Bottom side anchor.
    RectAnchorPoint? Bottom,
    // Top side anchor.
    RectAnchorPoint? Top,
    // Whether anchors will be recalculated on every update.
    Il2Cpp.UIRect.AnchorUpdate UpdateMode
)
{
    /// <summary>
    /// Reads the 4-side anchor configuration if at least one side is anchored.
    /// </summary>
    public static RectAnchorStyle? TryFrom(Il2Cpp.UIRect source)
    {
        if (!source.isAnchored)
        {
            return null;
        }

        return new RectAnchorStyle(
            Left: RectAnchorPoint.TryFrom(source.leftAnchor),
            Right: RectAnchorPoint.TryFrom(source.rightAnchor),
            Bottom: RectAnchorPoint.TryFrom(source.bottomAnchor),
            Top: RectAnchorPoint.TryFrom(source.topAnchor),
            UpdateMode: source.updateAnchors
        );
    }

    /// <summary>
    /// Applies the 4-side anchor configuration to a target rect against the specified transform.
    /// </summary>
    public void ApplyTo(Il2Cpp.UIRect target, Transform anchorTarget)
    {
        ApplyPoint(Left, target.leftAnchor, anchorTarget);
        ApplyPoint(Right, target.rightAnchor, anchorTarget);
        ApplyPoint(Bottom, target.bottomAnchor, anchorTarget);
        ApplyPoint(Top, target.topAnchor, anchorTarget);

        target.updateAnchors = UpdateMode;
        target.ResetAndUpdateAnchors();
    }

    private static void ApplyPoint(
        RectAnchorPoint? style,
        Il2Cpp.UIRect.AnchorPoint targetPoint,
        Transform anchorTarget)
    {
        if (style is { } point)
        {
            point.ApplyTo(targetPoint, anchorTarget);
        }
        else
        {
            targetPoint.target = null;
        }
    }

    public static RectAnchorStyle Fill(
        Vector2Int bleed = default,
        Il2Cpp.UIRect.AnchorUpdate updateMode = Il2Cpp.UIRect.AnchorUpdate.OnEnable
    ) => new(
        Left: new RectAnchorPoint(0f, -bleed.x),
        Right: new RectAnchorPoint(1f, bleed.x),
        Bottom: new RectAnchorPoint(0f, -bleed.y),
        Top: new RectAnchorPoint(1f, bleed.y),
        UpdateMode: updateMode
    );

}
