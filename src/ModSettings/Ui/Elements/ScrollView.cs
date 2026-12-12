using UnityEngine;

using ModSettings.Ui.Styles;

namespace ModSettings.Ui.Elements;

internal readonly record struct ScrollViewLayout(
    float ViewportHeight,
    float ClipTopPadding,
    float ClipSoftnessY,
    Vector3 ContentOrigin,
    float StepSize,
    Vector3 ScrollbarPosition
);

internal sealed class ScrollView : Element
{
    private const float ClipWidth = 4000f;

    private readonly ScrollViewLayout _layout;
    private readonly GameObject _contentRoot;
    private readonly Scrollbar? _scrollbar;

    private float _maxScrollOffset;
    private float _scrollOffset;

    public GameObject ContentRoot => _contentRoot;
    public float ScrollOffset => _scrollOffset;
    public bool CanScroll => _maxScrollOffset > 0f;

    public event Action<float>? OnScrolled;

    public ScrollView(
        GameObject parent,
        int panelDepth,
        ScrollViewLayout layout,
        ScrollbarStyle? scrollbarStyle = null,
        int? layer = null
    ) : base(parent, "ScrollView", layer)
    {
        _layout = layout;
        _contentRoot = CreateScrollPanel(panelDepth);
        _scrollbar = CreateScrollbar(scrollbarStyle);
    }

    public void SetContentHeight(float totalHeight)
    {
        if (IsDisposed)
        {
            return;
        }

        _maxScrollOffset = Mathf.Max(0f, totalHeight - _layout.ViewportHeight);
        _scrollbar?.SetRange(_layout.ViewportHeight, totalHeight);
        SetScrollOffset(0f, syncScrollbar: true, playSound: false);
    }

    public void ScrollTo(float offset, bool playSound = false)
        => SetScrollOffset(offset, syncScrollbar: true, playSound);

    public void ScrollBy(float delta, bool playSound = false)
    {
        if (IsDisposed || _maxScrollOffset <= 0f)
        {
            return;
        }

        SetScrollOffset(_scrollOffset + delta, syncScrollbar: true, playSound);
    }

    public void EnsureVisible(float itemOffsetY, float topMargin, float bottomMargin)
    {
        if (IsDisposed || _maxScrollOffset <= 0f)
        {
            return;
        }

        float topVisible = _scrollOffset + topMargin;
        float bottomVisible = _scrollOffset + _layout.ViewportHeight - bottomMargin;

        if (itemOffsetY < topVisible)
        {
            ScrollTo(itemOffsetY - topMargin, playSound: false);
        }
        else if (itemOffsetY > bottomVisible)
        {
            ScrollTo(itemOffsetY - _layout.ViewportHeight + bottomMargin, playSound: false);
        }
    }

    protected override void OnDispose()
    {
        OnScrolled = null;

        if (_scrollbar is not null)
        {
            _scrollbar.OnPositionChanged -= HandleScrollbarPositionChanged;
            _scrollbar.OnStepRequested -= HandleScrollbarStep;
            _scrollbar.Dispose();
        }
    }

    private void SetScrollOffset(float offset, bool syncScrollbar, bool playSound)
    {
        if (IsDisposed || _contentRoot == null)
        {
            return;
        }

        float clamped = Mathf.Clamp(offset, 0f, _maxScrollOffset);
        float expectedY = _layout.ContentOrigin.y + clamped;

        if (Mathf.Approximately(clamped, _scrollOffset)
            && Mathf.Approximately(_contentRoot.transform.localPosition.y, expectedY))
        {
            return;
        }

        _scrollOffset = clamped;
        _contentRoot.transform.localPosition = new Vector3(
            _layout.ContentOrigin.x,
            expectedY,
            _layout.ContentOrigin.z
        );

        if (syncScrollbar)
        {
            _scrollbar?.SetPosition(_maxScrollOffset > 0f ? _scrollOffset / _maxScrollOffset : 0f);
        }

        OnScrolled?.Invoke(_scrollOffset);

        if (playSound)
        {
            Il2Cpp.GameAudioManager.PlayGUIScroll();
        }
    }

    private void HandleScrollbarPositionChanged(float normalizedPosition)
        => SetScrollOffset(normalizedPosition * _maxScrollOffset, syncScrollbar: false, playSound: false);

    private void HandleScrollbarStep(int direction)
        => ScrollBy(direction * _layout.StepSize, playSound: true);

    private GameObject CreateScrollPanel(int panelDepth)
    {
        float clipHeight = _layout.ViewportHeight + _layout.ClipTopPadding;
        float clipCenterY = (_layout.ClipTopPadding - _layout.ViewportHeight) * 0.5f;

        GameObject clipObject = CreateChild("ScrollPanel");
        Il2Cpp.UIPanel scrollPanel = clipObject.AddComponent<Il2Cpp.UIPanel>();
        scrollPanel.depth = panelDepth;
        scrollPanel.clipping = Il2Cpp.UIDrawCall.Clipping.SoftClip;
        scrollPanel.clipSoftness = new Vector2(0f, _layout.ClipSoftnessY);
        scrollPanel.baseClipRegion = new Vector4(
            x: 0f,
            y: clipCenterY,
            z: ClipWidth,
            w: clipHeight
        );

        GameObject contentRoot = CreateChild(clipObject, "Content");
        contentRoot.transform.localPosition = _layout.ContentOrigin;
        return contentRoot;
    }

    private Scrollbar? CreateScrollbar(ScrollbarStyle? style)
    {
        if (style is null)
        {
            return null;
        }

        // Scrollbar is a sibling of ScrollPanel so SoftClip does not clip its step buttons.
        Scrollbar? scrollbar = Scrollbar.TryCreate(
            Root,
            style,
            Mathf.RoundToInt(_layout.ViewportHeight),
            Layer
        );

        if (scrollbar is null)
        {
            return null;
        }

        scrollbar.Root.transform.localPosition = _layout.ScrollbarPosition;
        scrollbar.OnPositionChanged += HandleScrollbarPositionChanged;
        scrollbar.OnStepRequested += HandleScrollbarStep;
        return scrollbar;
    }
}
