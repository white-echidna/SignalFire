using UnityEngine;

using ModSettings.Ui.Styles;
using ModSettings.Ui.Styles.Primitives;

#pragma warning disable IDE0031

namespace ModSettings.Ui.Elements;

internal sealed class Breadcrumbs : Element
{
    private readonly List<Il2Cpp.UIWidget> _widgets = [];

    public Breadcrumbs(
        GameObject parent,
        Il2Cpp.UILabel? anchorHeader,
        BreadcrumbsStyle style,
        int layer,
        IReadOnlyList<string> segments
    ) : base(parent, "Breadcrumbs", layer)
    {
        if (anchorHeader == null || segments.Count == 0)
        {
            return;
        }

        LabelStyle labelStyle = style.Label ?? LabelStyle.From(anchorHeader);
        FontSizeConfig headerFontSize = FontSizeConfig.From(anchorHeader);

        Il2Cpp.UIWidget previous = anchorHeader;
        Transform anchorTransform = anchorHeader.transform;

        for (int i = 0; i < segments.Count; i++)
        {
            if (style.Arrow != null)
            {
                Il2Cpp.UISprite arrow = CreateChild(Root, $"Arrow_{i}", layer)
                    .AddComponent<Il2Cpp.UISprite>();

                style.Arrow.ApplyTo(arrow);
                arrow.rawPivot = Il2Cpp.UIWidget.Pivot.Center;

                SetupLeftAnchor(arrow, previous.transform, style.ArrowLeftOffset);
                SetupRightAnchor(arrow, previous.transform, style.ArrowRightOffset);
                SetupVerticalAnchors(
                    arrow, anchorTransform,
                    0f, style.ArrowBottomOffset,
                    1f, style.ArrowTopOffset
                );
                FinalizeAnchors(arrow);

                _widgets.Add(arrow);
                previous = arrow;
            }

            Il2Cpp.UILabel label = CreateChild(Root, $"Segment_{i}", layer)
                .AddComponent<Il2Cpp.UILabel>();

            labelStyle.ApplyTo(label);
            headerFontSize.ApplyTo(label);

            label.rawPivot = Il2Cpp.UIWidget.Pivot.Left;
            label.overflowMethod = Il2Cpp.UILabel.Overflow.ResizeFreely;

            string localizedText = Il2Cpp.Localization.Get(segments[i]);
            label.text = (localizedText ?? string.Empty).ToUpperInvariant();

            SetupLeftAnchor(label, previous.transform, style.LabelLeftOffset);
            label.rightAnchor.target = null;
            SetupVerticalAnchors(label, anchorTransform, 0f, 0f, 1f, 0f);
            FinalizeAnchors(label);

            _widgets.Add(label);
            previous = label;
        }
    }

    public void RefreshAnchors()
    {
        for (int i = 0; i < _widgets.Count; i++)
        {
            if (_widgets[i] != null)
            {
                _widgets[i].ResetAndUpdateAnchors();
            }
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _widgets.Clear();
        }
        base.Dispose(disposing);
    }

    private static void SetupLeftAnchor(Il2Cpp.UIWidget widget, Transform target, float gap)
    {
        widget.leftAnchor.target = target;
        widget.leftAnchor.Set(1f, gap);
    }

    private static void SetupRightAnchor(Il2Cpp.UIWidget widget, Transform target, float gap)
    {
        widget.rightAnchor.target = target;
        widget.rightAnchor.Set(1f, gap);
    }

    private static void SetupVerticalAnchors(
        Il2Cpp.UIWidget widget,
        Transform anchorTarget,
        float bottomSet, float bottomOffset,
        float topSet, float topOffset)
    {
        widget.bottomAnchor.target = anchorTarget;
        widget.bottomAnchor.Set(bottomSet, bottomOffset);
        widget.topAnchor.target = anchorTarget;
        widget.topAnchor.Set(topSet, topOffset);
    }

    private static void FinalizeAnchors(Il2Cpp.UIWidget widget)
    {
        widget.updateAnchors = Il2Cpp.UIRect.AnchorUpdate.OnEnable;
        widget.ResetAndUpdateAnchors();
    }
}
