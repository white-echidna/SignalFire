using UnityEngine;

using ModSettings.Ui.Styles;

namespace ModSettings.Ui.Elements;

internal sealed class OptionList : Element
{
    private const int ScrollPanelDepthOffset = 5;

    private readonly record struct RowEntry(
        OptionRow Row,
        float OffsetY,
        string? Description
    );

    private readonly OptionListStyle _style;
    private readonly ScrollView _scrollView;
    private readonly DescriptionPanel? _description;
    private readonly MenuInputRepeater _verticalRepeater;
    private readonly List<RowEntry> _rows = [];

    private float _cursorY;
    private int _selectedIndex = -1;
    private Vector3 _lastMousePosition;

    public OptionList(
        GameObject parent,
        int parentPanelDepth,
        OptionListStyle style,
        MenuRepeatTiming repeatTiming,
        int? layer = null
    ) : base(parent, "OptionList", layer)
    {
        ArgumentNullException.ThrowIfNull(style);

        _style = style;
        _verticalRepeater = new MenuInputRepeater(repeatTiming);

        ConfigureAnchor(style);

        _scrollView = CreateScrollView(parentPanelDepth, style);
        _scrollView.OnScrolled += HandleScrolled;

        _description = DescriptionPanel.TryCreate(
            Root,
            style.Description.Label,
            style.Description.OffsetX,
            style.FirstRowOffset.y,
            style.ViewportHeight,
            Layer
        );
    }

    public void AddSectionHeader(string title)
    {
        if (IsDisposed || _style.SectionHeader is null)
        {
            return;
        }

        if (_cursorY > 0f)
        {
            _cursorY += _style.RowSpacing * 0.6f;
        }

        GameObject headerObj = CreateChild(_scrollView.ContentRoot, $"Section_{title}");
        headerObj.transform.localPosition = new Vector3(0f, -_cursorY, 0f);

        Il2Cpp.UILabel label = headerObj.AddComponent<Il2Cpp.UILabel>();
        _style.SectionHeader.ApplyTo(label);
        label.text = (title ?? string.Empty).ToUpperInvariant();

        _cursorY += _style.RowSpacing;
    }

    public OptionRow<TControl>? AddRow<TControl>(
        string name,
        string title,
        string? description,
        Func<GameObject, TControl?> controlFactory
    ) where TControl : Control
    {
        if (IsDisposed)
        {
            return null;
        }

        OptionRow<TControl>? row = OptionRow.TryCreate(
            _scrollView.ContentRoot,
            name,
            title,
            _style.Row,
            controlFactory,
            Layer
        );

        if (row is null)
        {
            return null;
        }

        row.Root.transform.localPosition = new Vector3(0f, -_cursorY, 0f);
        _rows.Add(new RowEntry(row, _cursorY, description));
        _cursorY += _style.RowSpacing;

        return row;
    }

    public void FinalizeLayout()
    {
        if (IsDisposed)
        {
            return;
        }

        _scrollView.SetContentHeight(_cursorY);
        _lastMousePosition = Input.mousePosition;

        if (_rows.Count > 0)
        {
            SelectRow(0);
        }
    }

    public void ResetInput()
    {
        if (IsDisposed)
        {
            return;
        }

        _verticalRepeater.Reset();

        if (_selectedIndex >= 0 && _selectedIndex < _rows.Count)
        {
            _rows[_selectedIndex].Row.ResetInput();
        }

        _lastMousePosition = Input.mousePosition;
    }

    public void Update(NavigationInput input)
    {
        if (IsDisposed || _rows.Count == 0)
        {
            return;
        }

        UpdateMouseHover();
        UpdateNavigation(input);
        UpdateScrollWheel(input.ScrollDirection);
    }

    protected override void OnDispose()
    {
        _scrollView.OnScrolled -= HandleScrolled;
        _verticalRepeater.Reset();

        // Dispose rows before ScrollView so native delegates are cleared while objects are alive.
        for (int i = 0; i < _rows.Count; i++)
        {
            _rows[i].Row.Dispose();
        }

        _rows.Clear();
        _description?.Dispose();
        _scrollView.Dispose();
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

    private void UpdateNavigation(NavigationInput input)
    {
        int vertStep = _verticalRepeater.Poll(input.Vertical, input.DeltaTime);
        if (vertStep != 0)
        {
            int count = _rows.Count;
            int baseIndex = _selectedIndex < 0 ? 0 : _selectedIndex;
            int nextIndex = ((baseIndex + vertStep) % count + count) % count;

            if (nextIndex != _selectedIndex)
            {
                SelectRow(nextIndex);
                EnsureSelectedVisible();
                Il2Cpp.GameAudioManager.PlayGUIScroll();
            }
        }

        if (_selectedIndex >= 0 && _selectedIndex < _rows.Count)
        {
            _rows[_selectedIndex].Row.HandleInput(input.Horizontal, input.DeltaTime);
        }
    }

    private void UpdateScrollWheel(int scrollDirection)
    {
        if (scrollDirection != 0)
        {
            _scrollView.ScrollBy(scrollDirection * _style.RowSpacing * 2f, playSound: true);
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
        RowEntry entry = _rows[_selectedIndex];
        entry.Row.SetHighlighted(true);

        _description?.SetContent(entry.Description, GetSelectedAnchorY());
    }

    private void EnsureSelectedVisible()
    {
        if (_selectedIndex < 0 || _selectedIndex >= _rows.Count)
        {
            return;
        }

        if (_selectedIndex == 0)
        {
            _scrollView.ScrollTo(0f, playSound: false);
            return;
        }

        _scrollView.EnsureVisible(
            _rows[_selectedIndex].OffsetY,
            topMargin: _style.RowSpacing,
            bottomMargin: _style.RowSpacing * 2f
        );
    }

    private void HandleScrolled(float _)
    {
        if (_selectedIndex >= 0 && _selectedIndex < _rows.Count)
        {
            _description?.UpdatePosition(GetSelectedAnchorY());
        }
    }

    private float GetSelectedAnchorY()
        => _style.FirstRowOffset.y - (_rows[_selectedIndex].OffsetY - _scrollView.ScrollOffset);

    private void ConfigureAnchor(OptionListStyle style)
    {
        Il2Cpp.UIAnchor anchor = Root.AddComponent<Il2Cpp.UIAnchor>();
        anchor.uiCamera = Il2Cpp.NGUITools.FindCameraForLayer(Layer);
        style.Anchor.ApplyTo(anchor);
    }

    private ScrollView CreateScrollView(int parentPanelDepth, OptionListStyle style)
    {
        float highlightTop = style.Row.Highlight is not null
            ? style.Row.HighlightOffset.y + style.Row.Highlight.Widget.Height * 0.5f
            : style.RowSpacing * 0.5f;

        float clipTopPadding = Mathf.Max(style.RowSpacing * 0.5f, highlightTop)
                             + style.ClipSoftnessY
                             + 2f;

        Vector3 scrollbarPosition = new(
            style.Description.OffsetX - style.Scrollbar.MarginLeftFromDescription,
            style.FirstRowOffset.y - style.ViewportHeight * 0.5f,
            0f
        );

        ScrollViewLayout layout = new(
            ViewportHeight: style.ViewportHeight,
            ClipTopPadding: clipTopPadding,
            ClipSoftnessY: style.ClipSoftnessY,
            ContentOrigin: style.FirstRowOffset,
            StepSize: style.RowSpacing,
            ScrollbarPosition: scrollbarPosition
        );

        return new ScrollView(
            Root,
            parentPanelDepth + ScrollPanelDepthOffset,
            layout,
            style.Scrollbar,
            Layer
        );
    }
}
