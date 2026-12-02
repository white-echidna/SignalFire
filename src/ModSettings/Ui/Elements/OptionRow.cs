using UnityEngine;

using ModSettings.Ui.Styles;

#pragma warning disable IDE0031

namespace ModSettings.Ui.Elements;

internal abstract class OptionRow : Element
{
    public Il2Cpp.UILabel NameLabel { get; }
    public GameObject? HighlightObject { get; }
    public string? Description { get; }
    protected GameObject ControlSlot { get; }

    private readonly Il2Cpp.UISprite? _highlightSprite;
    private readonly TweenAlphaStyle _highlightFade;

    protected OptionRow(
        GameObject parent,
        string name,
        string title,
        string? description,
        OptionRowStyle rowStyle,
        int layer
    ) : base(parent, name, layer)
    {
        Description = description;
        _highlightFade = rowStyle.HighlightFade;

        if (rowStyle.Highlight != null)
        {
            GameObject backgroundObject = CreateChild(Root, "Highlight", layer);
            _highlightSprite = backgroundObject.AddComponent<Il2Cpp.UISprite>();
            rowStyle.Highlight.ApplyTo(_highlightSprite);
            _highlightSprite.alpha = _highlightFade.From;
            backgroundObject.transform.localPosition = rowStyle.HighlightOffset;
            backgroundObject.SetActive(false);
            HighlightObject = backgroundObject;
        }

        GameObject hitArea = CreateChild(Root, "HitArea", layer);
        Il2Cpp.UIWidget hitWidget = hitArea.AddComponent<Il2Cpp.UIWidget>();
        hitWidget.depth = -100;
        hitWidget.rawPivot = Il2Cpp.UIWidget.Pivot.Left;
        hitWidget.width = rowStyle.HitAreaWidth;
        hitWidget.height = rowStyle.HitAreaHeight;

        BoxCollider collider = hitArea.AddComponent<BoxCollider>();
        collider.center = new Vector3(hitWidget.width * 0.5f, 0f, 0f);
        collider.size = new Vector3(hitWidget.width, hitWidget.height, 0f);

        GameObject labelObject = CreateChild(Root, "Label", layer);
        NameLabel = labelObject.AddComponent<Il2Cpp.UILabel>();
        rowStyle.Name?.ApplyTo(NameLabel);
        NameLabel.transform.localPosition = Vector3.zero;

        string localizedTitle = Il2Cpp.Localization.Get(title);
        NameLabel.text = localizedTitle ?? string.Empty;

        ControlSlot = CreateChild(Root, "ControlSlot", layer);
        ControlSlot.transform.localPosition = new Vector3(
            rowStyle.ControlOffset.x,
            rowStyle.ControlOffset.y,
            0f
        );
    }

    public void SetHighlighted(bool highlighted, bool instant = false)
    {
        if (HighlightObject == null || _highlightSprite == null)
        {
            return;
        }

        if (!highlighted)
        {
            Il2Cpp.TweenAlpha? activeTween = HighlightObject.GetComponent<Il2Cpp.TweenAlpha>();
            if (activeTween != null)
            {
                activeTween.enabled = false;
            }
            _highlightSprite.alpha = _highlightFade.From;
            HighlightObject.SetActive(false);
            return;
        }

        HighlightObject.SetActive(true);
        _highlightSprite.alpha = _highlightFade.From;

        if (instant || _highlightFade.Duration <= 0f)
        {
            _highlightSprite.alpha = _highlightFade.To;
            return;
        }

        Il2Cpp.TweenAlpha tween = Il2Cpp.TweenAlpha.Begin(
            HighlightObject,
            _highlightFade.Duration,
            _highlightFade.To
        );

        if (tween != null)
        {
            tween.ignoreTimeScale = _highlightFade.IgnoreTimeScale;
        }
    }

    public virtual void HandleHorizontalInput(int rawDir, float deltaTime) { }
    public virtual void ResetInput() { }

    public static OptionRow<ComboBox> From(
        GameObject parent,
        string id,
        string title,
        string? description,
        OptionRowStyle rowStyle,
        ComboBoxStyle comboBoxStyle,
        MenuRepeatTiming repeatTiming,
        int layer
    )
    {
        return new OptionRow<ComboBox>(
            parent,
            $"Row_{id}",
            title,
            description,
            rowStyle,
            layer,
            slot => new ComboBox(slot, comboBoxStyle, repeatTiming, layer),
            (comboBox, dir, dt) => comboBox.HandleHorizontalInput(dir, dt),
            comboBox => comboBox.ResetInput()
        );
    }

    public static OptionRow<Slider> From(
        GameObject parent,
        string id,
        string title,
        string? description,
        OptionRowStyle rowStyle,
        SliderStyle sliderStyle,
        SliderRepeatTiming repeatTiming,
        int layer
    )
    {
        return new OptionRow<Slider>(
            parent,
            $"Row_{id}",
            title,
            description,
            rowStyle,
            layer,
            slot => new Slider(slot, sliderStyle, repeatTiming, layer),
            (slider, dir, dt) => slider.HandleHorizontalInput(dir, dt),
            slider => slider.ResetInput()
        );
    }
}

internal sealed class OptionRow<TControl> : OptionRow
    where TControl : Element
{
    private readonly Action<TControl, int, float>? _onHorizontalInput;
    private readonly Action<TControl>? _onResetInput;

    public TControl Control { get; }

    internal OptionRow(
        GameObject parent,
        string name,
        string title,
        string? description,
        OptionRowStyle rowStyle,
        int layer,
        Func<GameObject, TControl> controlFactory,
        Action<TControl, int, float>? onHorizontalInput = null,
        Action<TControl>? onResetInput = null
    ) : base(parent, name, title, description, rowStyle, layer)
    {
        Control = controlFactory(ControlSlot);
        _onHorizontalInput = onHorizontalInput;
        _onResetInput = onResetInput;
    }

    public override void HandleHorizontalInput(int rawDir, float deltaTime)
    {
        _onHorizontalInput?.Invoke(Control, rawDir, deltaTime);
    }

    public override void ResetInput()
    {
        _onResetInput?.Invoke(Control);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Control?.Dispose();
        }

        base.Dispose(disposing);
    }
}
