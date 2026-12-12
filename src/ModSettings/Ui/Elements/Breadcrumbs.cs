using UnityEngine;

using ModSettings.Ui.Styles;
using ModSettings.Ui.Styles.Primitives;

namespace ModSettings.Ui.Elements;

internal sealed class Breadcrumbs : Element
{
    private readonly List<Il2Cpp.UIWidget> _widgets = [];

    private Breadcrumbs(
        GameObject parent,
        Transform anchor,
        BreadcrumbsStyle style,
        IReadOnlyList<string> segments,
        int? layer
    ) : base(parent, "Breadcrumbs", layer)
    {
        CreateBreadcrumbs(
            anchor,
            style,
            segments
        );
    }

    public static Breadcrumbs? TryCreate(
        GameObject parent,
        Il2Cpp.UIRect? anchor,
        BreadcrumbsStyle style,
        IReadOnlyList<string> segments,
        int? layer = null
    )
    {
        ArgumentNullException.ThrowIfNull(style);
        ArgumentNullException.ThrowIfNull(segments);

        if (anchor == null || segments.Count == 0)
        {
            return null;
        }

        if (style.Label is null && style.Arrow is null)
        {
            return null;
        }

        return new Breadcrumbs(
            parent,
            anchor.transform,
            style,
            segments,
            layer
        );
    }

    public void Refresh()
    {
        for (int i = 0; i < _widgets.Count; i++)
        {
            Il2Cpp.UIWidget widget = _widgets[i];
            if (widget != null)
            {
                widget.ResetAndUpdateAnchors();
            }
        }
    }

    protected override void OnDispose()
    {
        _widgets.Clear();
    }

    private void CreateBreadcrumbs(
        Transform anchor,
        BreadcrumbsStyle style,
        IReadOnlyList<string> segments
    )
    {
        LabelStyle? segmentStyle = null;
        if (style.Label is not null)
        {
            segmentStyle = style.Label with
            {
                OverflowMethod = Il2Cpp.UILabel.Overflow.ResizeFreely,
                Widget = style.Label.Widget with
                {
                    Pivot = Il2Cpp.UIWidget.Pivot.Left
                }
            };
        }

        SpriteStyle? arrowStyle = null;
        if (style.Arrow is not null)
        {
            arrowStyle = style.Arrow with
            {
                Widget = style.Arrow.Widget with
                {
                    Pivot = Il2Cpp.UIWidget.Pivot.Center
                }
            };
        }

        CreateSegments(
            segments,
            anchor,
            segmentStyle,
            style.LabelLeftOffset,
            arrowStyle,
            style.ArrowOffsets
        );
    }

    private void CreateSegments(
        IReadOnlyList<string> segments,
        Transform anchor,
        LabelStyle? segmentStyle,
        int labelLeftOffset,
        SpriteStyle? arrowStyle,
        BreadcrumbsArrowOffsets arrowOffsets
    )
    {
        Transform previous = anchor;
        for (int i = 0; i < segments.Count; i++)
        {
            if (arrowStyle is not null)
            {
                Il2Cpp.UISprite arrow = CreateArrow(
                    i,
                    arrowStyle,
                    arrowOffsets,
                    previous,
                    anchor
                );

                _widgets.Add(arrow);
                previous = arrow.transform;
            }

            if (segmentStyle is not null)
            {
                Il2Cpp.UILabel label = CreateSegmentLabel(
                    i,
                    segmentStyle,
                    labelLeftOffset,
                    segments[i],
                    previous,
                    anchor
                );

                _widgets.Add(label);
                previous = label.transform;
            }
        }
    }

    private Il2Cpp.UISprite CreateArrow(
        int index,
        SpriteStyle style,
        BreadcrumbsArrowOffsets offsets,
        Transform previous,
        Transform verticalAnchor
    )
    {
        GameObject arrow = CreateChild($"Arrow_{index}");
        Il2Cpp.UISprite sprite = arrow.AddComponent<Il2Cpp.UISprite>();

        style.ApplyTo(sprite);

        sprite
            .AnchorLeftToRightEdge(previous, offsets.Left)
            .AnchorRightToRightEdge(previous, offsets.Right)
            .AnchorVerticalSpan(verticalAnchor, offsets.Bottom, offsets.Top)
            .FinalizeAnchors();

        return sprite;
    }

    private Il2Cpp.UILabel CreateSegmentLabel(
        int index,
        LabelStyle style,
        int leftOffset,
        string segmentHeader,
        Transform previous,
        Transform verticalAnchor
    )
    {
        GameObject segment = CreateChild($"Segment_{index}");
        Il2Cpp.UILabel label = segment.AddComponent<Il2Cpp.UILabel>();

        style.ApplyTo(label);
        label.text = segmentHeader;

        label
            .AnchorLeftToRightEdge(previous, leftOffset)
            .ClearRightAnchor()
            .AnchorVerticalSpan(verticalAnchor)
            .FinalizeAnchors();

        return label;
    }
}

internal static class RectAnchorExtensions
{
    public static T AnchorLeftToRightEdge<T>(this T rect, Transform target, int offset = 0)
        where T : Il2Cpp.UIRect
    {
        rect.leftAnchor.target = target;
        rect.leftAnchor.Set(1f, offset);
        return rect;
    }

    public static T AnchorRightToRightEdge<T>(this T rect, Transform target, int offset = 0)
        where T : Il2Cpp.UIRect
    {
        rect.rightAnchor.target = target;
        rect.rightAnchor.Set(1f, offset);
        return rect;
    }

    public static T ClearRightAnchor<T>(this T rect)
        where T : Il2Cpp.UIRect
    {
        rect.rightAnchor.target = null;
        return rect;
    }

    public static T AnchorVerticalSpan<T>(
        this T rect,
        Transform target,
        int bottomOffset = 0,
        int topOffset = 0
    ) where T : Il2Cpp.UIRect
    {
        rect.bottomAnchor.target = target;
        rect.bottomAnchor.Set(0f, bottomOffset);
        rect.topAnchor.target = target;
        rect.topAnchor.Set(1f, topOffset);
        return rect;
    }

    public static T FinalizeAnchors<T>(
        this T rect,
        Il2Cpp.UIRect.AnchorUpdate updateMode = Il2Cpp.UIRect.AnchorUpdate.OnEnable
    ) where T : Il2Cpp.UIRect
    {
        rect.updateAnchors = updateMode;
        rect.ResetAndUpdateAnchors();
        return rect;
    }
}
