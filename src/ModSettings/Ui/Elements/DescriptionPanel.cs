using UnityEngine;

using ModSettings.Ui.Styles.Primitives;

namespace ModSettings.Ui.Elements;

internal sealed class DescriptionPanel : Element
{
    private readonly Il2Cpp.UILabel _label;
    private readonly float _offsetX;
    private readonly float _maxTopY;
    private readonly float _viewportHeight;

    private DescriptionPanel(
        GameObject parent,
        LabelStyle baseStyle,
        float offsetX,
        float topY,
        float viewportHeight,
        int? layer
    ) : base(parent, "Description", layer)
    {
        _offsetX = offsetX;
        _maxTopY = topY;
        _viewportHeight = viewportHeight;

        LabelStyle descriptionStyle = baseStyle with
        {
            OverflowMethod = Il2Cpp.UILabel.Overflow.ResizeHeight
        };

        Root.transform.localPosition = new Vector3(_offsetX, _maxTopY, 0f);

        _label = Root.AddComponent<Il2Cpp.UILabel>();
        descriptionStyle.ApplyTo(_label);
        _label.text = string.Empty;

        SetActive(false);
    }

    public static DescriptionPanel? TryCreate(
        GameObject parent,
        LabelStyle? labelStyle,
        float offsetX,
        float topY,
        float viewportHeight,
        int? layer = null
    )
    {
        if (labelStyle is null)
        {
            return null;
        }

        return new DescriptionPanel(
            parent,
            labelStyle,
            offsetX,
            topY,
            viewportHeight,
            layer
        );
    }

    public void SetContent(string? text, float anchorY)
    {
        if (IsDisposed || _label == null)
        {
            return;
        }

        string resolved = text ?? string.Empty;
        bool hasText = resolved.Length > 0;

        _label.text = resolved;
        SetActive(hasText);

        if (hasText)
        {
            _label.ProcessText();
            UpdatePosition(anchorY);
        }
    }

    public void UpdatePosition(float anchorY)
    {
        if (IsDisposed || _label == null || Root == null || !Root.activeSelf)
        {
            return;
        }

        float minTopY = Mathf.Min(_maxTopY, _maxTopY - _viewportHeight + _label.height);
        float clampedY = Mathf.Clamp(anchorY, minTopY, _maxTopY);

        Root.transform.localPosition = new Vector3(_offsetX, clampedY, 0f);
    }
}
