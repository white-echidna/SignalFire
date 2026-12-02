using UnityEngine;

using ModSettings.Ui.Styles;

namespace ModSettings.Ui.Elements;

internal sealed class OptionList : Element
{
    private const float ClipWidth = 4000f;

    private readonly record struct RowEntry(OptionRow Row, float OffsetY);

    private readonly OptionListStyle _style;
    private readonly GameObject _contentRoot;
    private readonly Il2Cpp.UILabel? _descriptionLabel;
    private readonly Scrollbar? _scrollbar;
    private readonly MenuInputRepeater _verticalRepeater;
    private readonly MenuRepeatTiming _menuTiming;
    private readonly List<RowEntry> _rows = [];

    private float _cursorY;
    private float _maxScrollOffset;
    private float _scrollOffset;
    private int _selectedIndex = -1;
    private Vector3 _lastMousePosition;

    public GameObject ContentRoot => _contentRoot;

    public OptionList(
        GameObject parent,
        int parentPanelDepth,
        OptionListStyle style,
        MenuRepeatTiming repeatTiming,
        int layer
    ) : base(parent, "OptionList", layer)
    {
        _style = style;
        _menuTiming = repeatTiming;
        _verticalRepeater = new MenuInputRepeater(repeatTiming);

        Il2Cpp.UIAnchor anchor = Root.AddComponent<Il2Cpp.UIAnchor>();
        anchor.uiCamera = Il2Cpp.NGUITools.FindCameraForLayer(layer);
        style.Anchor.ApplyTo(anchor);

        float highlightTop = style.Row.Highlight != null
            ? style.Row.HighlightOffset.y + style.Row.Highlight.Height * 0.5f
            : style.RowSpacing * 0.5f;

        float clipTopPadding = Mathf.Max(style.RowSpacing * 0.5f, highlightTop)
                             + style.ClipSoftnessY
                             + 2f;

        float clipHeight = style.ViewportHeight + clipTopPadding;
        float clipCenterY = (clipTopPadding - style.ViewportHeight) * 0.5f;

        GameObject clipObject = CreateChild(Root, "ScrollPanel", layer);
        Il2Cpp.UIPanel scrollPanel = clipObject.AddComponent<Il2Cpp.UIPanel>();
        scrollPanel.depth = parentPanelDepth + 5;
        scrollPanel.clipping = Il2Cpp.UIDrawCall.Clipping.SoftClip;
        scrollPanel.clipSoftness = new Vector2(0f, style.ClipSoftnessY);
        scrollPanel.baseClipRegion = new Vector4(
            x: 0f,
            y: clipCenterY,
            z: ClipWidth,
            w: clipHeight
        );

        _contentRoot = CreateChild(clipObject, "Content", layer);
        _contentRoot.transform.localPosition = style.FirstRowOffset;

        if (style.Description.Label != null)
        {
            GameObject descObj = CreateChild(Root, "Description", layer);
            descObj.transform.localPosition = new Vector3(
                style.Description.OffsetX,
                style.FirstRowOffset.y,
                0f
            );

            _descriptionLabel = descObj.AddComponent<Il2Cpp.UILabel>();
            style.Description.Label.ApplyTo(_descriptionLabel);
            _descriptionLabel.transform.localPosition = Vector3.zero;
            _descriptionLabel.overflowMethod = Il2Cpp.UILabel.Overflow.ResizeHeight;
            _descriptionLabel.text = string.Empty;
        }

        if (style.Scrollbar.Prefab != null)
        {
            _scrollbar = new Scrollbar(Root, style.Scrollbar, Mathf.RoundToInt(style.ViewportHeight), layer);
            _scrollbar.Root.transform.localPosition = new Vector3(
                style.Description.OffsetX - style.Scrollbar.MarginLeftFromDescription,
                style.FirstRowOffset.y - style.ViewportHeight * 0.5f,
                0f
            );
            _scrollbar.OnValueChanged += HandleScrollbarChanged;
            _scrollbar.OnStepRequested += HandleScrollbarStep;
        }
    }

    public void AddSectionHeader(string title)
    {
        if (_cursorY > 0f)
        {
            _cursorY += _style.RowSpacing * 0.6f;
        }

        GameObject headerObj = CreateChild(_contentRoot, $"Section_{title}", Layer);
        headerObj.transform.localPosition = new Vector3(0f, -_cursorY, 0f);

        Il2Cpp.UILabel label = headerObj.AddComponent<Il2Cpp.UILabel>();
        _style.SectionHeader?.ApplyTo(label);
        label.transform.localPosition = Vector3.zero;

        string localizedText = Il2Cpp.Localization.Get(title);
        label.text = (localizedText ?? string.Empty).ToUpperInvariant();

        _cursorY += _style.RowSpacing;
    }

    public void AddRow(OptionRow row)
    {
        row.Root.transform.localPosition = new Vector3(0f, -_cursorY, 0f);
        _rows.Add(new RowEntry(row, _cursorY));
        _cursorY += _style.RowSpacing;
    }

    public void FinalizeLayout()
    {
        float totalHeight = _cursorY;
        _maxScrollOffset = Mathf.Max(0f, totalHeight - _style.ViewportHeight);

        _scrollbar?.SetRange(_style.ViewportHeight, totalHeight);
        SetScrollOffset(0f, playSound: false);

        _lastMousePosition = Input.mousePosition;

        if (_rows.Count > 0)
        {
            SelectRow(0);
        }
    }

    public void Update(MonoBehaviour inputContext)
    {
        if (_rows.Count == 0)
        {
            return;
        }

        UpdateMouseHover();
        UpdateKeyboardAndGamepad(inputContext);
        UpdateMouseWheel(inputContext);
    }

    private void UpdateMouseHover()
    {
        Vector3 mousePos = Input.mousePosition;
        if (mousePos == _lastMousePosition)
        {
            return;
        }

        _lastMousePosition = mousePos;

        GameObject? hovered = Il2Cpp.UICamera.hoveredObject;
        if (hovered == null)
        {
            return;
        }

        Transform hoveredTransform = hovered.transform;
        for (int i = 0; i < _rows.Count; i++)
        {
            if (hoveredTransform.IsChildOf(_rows[i].Row.Root.transform))
            {
                SelectRow(i);
                return;
            }
        }
    }

    private void UpdateKeyboardAndGamepad(MonoBehaviour inputContext)
    {
        float dt = Time.unscaledDeltaTime;
        Vector2 nav = Il2Cpp.InputManager.GetMenuNavigationPrimary(inputContext)
                    + Il2Cpp.InputManager.GetMenuNavigationSecondary(inputContext);

        float deadzone = _menuTiming.Deadzone;

        int vertDir = nav.y > deadzone ? -1 : (nav.y < -deadzone ? +1 : 0);
        int vertStep = _verticalRepeater.Poll(vertDir, dt);
        if (vertStep != 0)
        {
            int nextIndex = Il2Cpp.Utils.Modulo(_selectedIndex + vertStep, _rows.Count);
            if (nextIndex != _selectedIndex)
            {
                SelectRow(nextIndex);
                EnsureSelectedVisible();
                Il2Cpp.GameAudioManager.PlayGUIScroll();
            }
        }

        if (_selectedIndex >= 0 && _selectedIndex < _rows.Count)
        {
            int horizDir = nav.x < -deadzone ? -1 : (nav.x > deadzone ? +1 : 0);
            _rows[_selectedIndex].Row.HandleHorizontalInput(horizDir, dt);
        }
    }

    private void UpdateMouseWheel(MonoBehaviour inputContext)
    {
        if (_maxScrollOffset <= 0f)
        {
            return;
        }

        float wheelStep = _style.RowSpacing * 2f;
        float wheel = Il2Cpp.InputManager.GetAxisScrollWheel(inputContext);
        if (wheel < 0f)
        {
            SetScrollOffset(_scrollOffset + wheelStep, playSound: true);
        }
        else if (wheel > 0f)
        {
            SetScrollOffset(_scrollOffset - wheelStep, playSound: true);
        }
    }

    private void SelectRow(int index)
    {
        if (index == _selectedIndex || index < 0 || index >= _rows.Count)
        {
            return;
        }

        if (_selectedIndex >= 0 && _selectedIndex < _rows.Count)
        {
            _rows[_selectedIndex].Row.SetHighlighted(false);
            _rows[_selectedIndex].Row.ResetInput();
        }

        _selectedIndex = index;
        _rows[_selectedIndex].Row.SetHighlighted(true);

        RefreshSelectedDescription();
    }

    private void RefreshSelectedDescription()
    {
        if (_descriptionLabel == null || _selectedIndex < 0 || _selectedIndex >= _rows.Count)
        {
            return;
        }

        RowEntry entry = _rows[_selectedIndex];
        string text = !string.IsNullOrEmpty(entry.Row.Description)
            ? Il2Cpp.Localization.Get(entry.Row.Description)
            : string.Empty;

        bool hasText = !string.IsNullOrEmpty(text);
        _descriptionLabel.text = text ?? string.Empty;

        if (_descriptionLabel.gameObject.activeSelf != hasText)
        {
            _descriptionLabel.gameObject.SetActive(hasText);
        }

        if (hasText)
        {
            _descriptionLabel.ProcessText();

            float rowVisibleY = _style.FirstRowOffset.y - (entry.OffsetY - _scrollOffset);
            float maxTopY = _style.FirstRowOffset.y;
            float minTopY = Mathf.Min(maxTopY, maxTopY - _style.ViewportHeight + _descriptionLabel.height);
            float clampedY = Mathf.Clamp(rowVisibleY, minTopY, maxTopY);

            _descriptionLabel.transform.localPosition = new Vector3(
                _style.Description.OffsetX,
                clampedY,
                0f
            );
        }
    }

    private void EnsureSelectedVisible()
    {
        if (_maxScrollOffset <= 0f || _selectedIndex < 0)
        {
            return;
        }

        if (_selectedIndex == 0)
        {
            SetScrollOffset(0f, playSound: false);
            return;
        }

        float rowY = _rows[_selectedIndex].OffsetY;
        float topVisible = _scrollOffset + _style.RowSpacing;
        float bottomVisible = _scrollOffset + _style.ViewportHeight - _style.RowSpacing * 2f;

        if (rowY < topVisible)
        {
            SetScrollOffset(rowY - _style.RowSpacing, playSound: false);
        }
        else if (rowY > bottomVisible)
        {
            SetScrollOffset(rowY - _style.ViewportHeight + _style.RowSpacing * 2f, playSound: false);
        }
    }

    private void HandleScrollbarChanged(float normalizedValue)
    {
        _scrollOffset = normalizedValue * _maxScrollOffset;
        ApplyContentScrollPosition();
        RefreshSelectedDescription();
    }

    private void HandleScrollbarStep(int direction)
    {
        if (_maxScrollOffset <= 0f)
        {
            return;
        }

        SetScrollOffset(_scrollOffset + direction * _style.RowSpacing, playSound: true);
    }

    private void SetScrollOffset(float offset, bool playSound)
    {
        float clamped = Mathf.Clamp(offset, 0f, _maxScrollOffset);
        float expectedY = _style.FirstRowOffset.y + clamped;

        if (Mathf.Approximately(clamped, _scrollOffset)
            && Mathf.Approximately(_contentRoot.transform.localPosition.y, expectedY))
        {
            return;
        }

        _scrollOffset = clamped;
        ApplyContentScrollPosition();

        _scrollbar?.SetValue(_maxScrollOffset > 0f ? _scrollOffset / _maxScrollOffset : 0f);
        RefreshSelectedDescription();

        if (playSound)
        {
            Il2Cpp.GameAudioManager.PlayGUIScroll();
        }
    }

    private void ApplyContentScrollPosition()
    {
        _contentRoot.transform.localPosition = new Vector3(
            _style.FirstRowOffset.x,
            _style.FirstRowOffset.y + _scrollOffset,
            _style.FirstRowOffset.z
        );
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_scrollbar != null)
            {
                _scrollbar.OnValueChanged -= HandleScrollbarChanged;
                _scrollbar.OnStepRequested -= HandleScrollbarStep;
                _scrollbar.Dispose();
            }

            _verticalRepeater.Reset();

            for (int i = 0; i < _rows.Count; i++)
            {
                _rows[i].Row.Dispose();
            }
            _rows.Clear();
        }

        base.Dispose(disposing);
    }
}
