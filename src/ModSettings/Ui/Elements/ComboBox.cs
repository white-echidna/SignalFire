using UnityEngine;

using ModSettings.Ui.Styles;
using ModSettings.Ui.Styles.Primitives;

#pragma warning disable IDE0031

namespace ModSettings.Ui.Elements;

internal sealed class ComboBox : Element
{
    private readonly Il2Cpp.UILabel _valueLabel;
    private readonly List<Il2Cpp.UIButton> _buttons = [];
    private readonly List<string> _items = [];
    private readonly MenuInputRepeater _repeater;
    private int _selectedIndex;

    public int SelectedIndex => _selectedIndex;
    public string SelectedValue => _items.Count > 0 ? _items[_selectedIndex] : string.Empty;
    public event Action<int>? OnChanged;

    public ComboBox(
        GameObject parent,
        ComboBoxStyle style,
        MenuRepeatTiming repeatTiming,
        int layer
    ) : base(parent, "ComboBox", layer)
    {
        _repeater = new MenuInputRepeater(repeatTiming);

        _valueLabel = CreateChild(Root, "Value", layer)
            .AddComponent<Il2Cpp.UILabel>();

        if (style.Value != null)
        {
            style.Value.ApplyTo(_valueLabel);
        }
        _valueLabel.rawPivot = Il2Cpp.UIWidget.Pivot.Center;

        CreateArrowButton("Decrease", style.ArrowLeftOffset, style.ArrowLeft, style, -1);
        CreateArrowButton("Increase", style.ArrowRightOffset, style.ArrowRight, style, +1);
    }

    private void CreateArrowButton(
        string name,
        Vector2 offset,
        SpriteStyle? spriteStyle,
        ComboBoxStyle style,
        int stepDirection
    )
    {
        GameObject btnObj = CreateChild(Root, name, Layer);
        btnObj.transform.localPosition = new Vector3(offset.x, offset.y, 0f);

        Il2Cpp.UISprite sprite = btnObj.AddComponent<Il2Cpp.UISprite>();
        spriteStyle?.ApplyTo(sprite);
        sprite.rawPivot = Il2Cpp.UIWidget.Pivot.Center;

        BoxCollider col = btnObj.AddComponent<BoxCollider>();
        col.center = Vector3.zero;
        col.size = new Vector3(style.ArrowColliderSize.x, style.ArrowColliderSize.y, 0f);

        Il2Cpp.UIButton button = btnObj.AddComponent<Il2Cpp.UIButton>();
        button.tweenTarget = btnObj;
        style.ArrowButtonColors.ApplyTo(button);

        Il2Cpp.EventDelegate.Set(button.onClick, new Action(() => Step(stepDirection)));
        _buttons.Add(button);
    }

    public void SetItems(IEnumerable<string> items, int initialIndex = 0)
    {
        _items.Clear();
        _items.AddRange(items);
        _selectedIndex = _items.Count > 0 ? Mathf.Clamp(initialIndex, 0, _items.Count - 1) : 0;
        RefreshLabel();
    }

    public void SetIndex(int index, bool notify = false)
    {
        if (_items.Count == 0)
        {
            return;
        }

        int clamped = Mathf.Clamp(index, 0, _items.Count - 1);
        if (clamped == _selectedIndex)
        {
            return;
        }

        _selectedIndex = clamped;
        RefreshLabel();

        if (notify)
        {
            OnChanged?.Invoke(_selectedIndex);
        }
    }

    public void HandleHorizontalInput(int rawDir, float deltaTime)
    {
        int step = _repeater.Poll(rawDir, deltaTime);
        if (step != 0)
        {
            Step(step);
        }
    }

    public void ResetInput()
    {
        _repeater.Reset();
    }

    public void Step(int delta)
    {
        if (_items.Count == 0)
        {
            return;
        }

        _selectedIndex = Il2Cpp.Utils.Modulo(_selectedIndex + delta, _items.Count);
        RefreshLabel();
        Il2Cpp.GameAudioManager.PlayGUIButtonClick();
        OnChanged?.Invoke(_selectedIndex);
    }

    private void RefreshLabel()
    {
        if (_items.Count > 0)
        {
            string localizedText = Il2Cpp.Localization.Get(_items[_selectedIndex]);
            _valueLabel.text = localizedText ?? string.Empty;
        }
        else
        {
            _valueLabel.text = string.Empty;
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            OnChanged = null;
            _repeater.Reset();

            for (int i = 0; i < _buttons.Count; i++)
            {
                if (_buttons[i] != null && _buttons[i].onClick != null)
                {
                    _buttons[i].onClick.Clear();
                }
            }
            _buttons.Clear();
            _items.Clear();
        }

        base.Dispose(disposing);
    }
}
