using System.Collections.Generic;

using UnityEngine;

namespace ModSettings.Ui;

internal sealed class Breadcrumbs : Element
{
    private readonly List<Il2Cpp.UIWidget> _widgets = [];

    public Breadcrumbs(
        GameObject parent,
        Il2Cpp.UILabel? anchorHeader,
        BreadcrumbsStyle style,
        int layer,
        IReadOnlyList<string> segments
    )
        : base(parent, "Breadcrumbs", layer)
    {
        if (anchorHeader == null || segments.Count == 0)
        {
            return;
        }

        LabelStyle labelStyle = style.Label ?? LabelStyle.From(anchorHeader);
        FontSizeConfig headerFontSize = FontSizeConfig.From(anchorHeader);

        Il2Cpp.UIWidget previous = anchorHeader;

        for (int i = 0; i < segments.Count; i++)
        {
            if (style.Arrow != null)
            {
                Il2Cpp.UISprite arrow = CreateChild(Root, $"Arrow_{i}", layer).AddComponent<Il2Cpp.UISprite>();
                style.Arrow.ApplyTo(arrow);
                arrow.pivot = Il2Cpp.UIWidget.Pivot.Center;

                arrow.leftAnchor.target = previous.transform;
                arrow.leftAnchor.Set(1f, style.Gap);
                arrow.rightAnchor.target = previous.transform;
                arrow.rightAnchor.Set(1f, style.Gap + style.Arrow.Width);

                arrow.bottomAnchor.target = anchorHeader.transform;
                arrow.bottomAnchor.Set(0.5f, -style.Arrow.Height * 0.5f);
                arrow.topAnchor.target = anchorHeader.transform;
                arrow.topAnchor.Set(0.5f, style.Arrow.Height * 0.5f);

                arrow.updateAnchors = Il2Cpp.UIRect.AnchorUpdate.OnEnable;
                arrow.ResetAndUpdateAnchors();

                _widgets.Add(arrow);
                previous = arrow;
            }

            Il2Cpp.UILabel label = CreateChild(Root, $"Segment_{i}", layer).AddComponent<Il2Cpp.UILabel>();
            labelStyle.ApplyTo(label);
            headerFontSize.ApplyTo(label);
            label.pivot = Il2Cpp.UIWidget.Pivot.Left;
            label.overflowMethod = Il2Cpp.UILabel.Overflow.ResizeFreely;
            label.text = Il2Cpp.Localization.Get(segments[i]).ToUpperInvariant();

            label.leftAnchor.target = previous.transform;
            label.leftAnchor.Set(1f, style.Gap);
            label.rightAnchor.target = null;

            label.bottomAnchor.target = anchorHeader.transform;
            label.bottomAnchor.Set(0f, 0f);
            label.topAnchor.target = anchorHeader.transform;
            label.topAnchor.Set(1f, 0f);

            label.updateAnchors = Il2Cpp.UIRect.AnchorUpdate.OnEnable;
            label.ResetAndUpdateAnchors();

            _widgets.Add(label);
            previous = label;
        }
    }

    public void RefreshAnchors()
    {
        for (int i = 0; i < _widgets.Count; i++)
        {
            _widgets[i].ResetAndUpdateAnchors();
        }
    }
}
