using System;
using System.Collections.Generic;

using UnityEngine;

namespace ModSettings.Ui;

internal sealed class ComboBox : Element
{
    private readonly Il2Cpp.UILabel _valueLabel;
    private readonly List<string> _items = [];
    private int _selectedIndex;

    public int SelectedIndex => _selectedIndex;
    public string SelectedValue => _items.Count > 0 ? _items[_selectedIndex] : string.Empty;
    public event Action<int>? OnChanged;

    public ComboBox(GameObject parent, ComboBoxStyle style, int layer)
        : base(parent, "ComboBox", layer)
    {
        GameObject valObj = CreateChild(Root, "Value", layer);
        _valueLabel = valObj.AddComponent<Il2Cpp.UILabel>();
        style.Value?.ApplyTo(_valueLabel);

        CreateArrowButton("Decrease", -style.ArrowHalfSpreadX, style.ArrowLeft, () => Step(-1));
        CreateArrowButton("Increase", +style.ArrowHalfSpreadX, style.ArrowRight, () => Step(+1));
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

    private void Step(int delta)
    {
        if (_items.Count == 0)
        {
            return;
        }

        _selectedIndex = (_selectedIndex + delta + _items.Count) % _items.Count;
        RefreshLabel();
        Il2Cpp.GameAudioManager.PlayGUIButtonClick();
        OnChanged?.Invoke(_selectedIndex);
    }

    private void RefreshLabel()
    {
        _valueLabel.text = _items.Count > 0
            ? Il2Cpp.Localization.Get(_items[_selectedIndex])
            : string.Empty;
    }

    private void CreateArrowButton(string name, float offsetX, SpriteStyle? spriteStyle, Action onClick)
    {
        GameObject btnObj = CreateChild(Root, name, Layer);
        btnObj.transform.localPosition = new Vector3(offsetX, 0f, 0f);

        Il2Cpp.UISprite sprite = btnObj.AddComponent<Il2Cpp.UISprite>();
        spriteStyle?.ApplyTo(sprite);

        BoxCollider col = btnObj.AddComponent<BoxCollider>();
        col.size = new Vector3(sprite.width + 8, sprite.height + 8, 0f);

        Il2Cpp.UIButton button = btnObj.AddComponent<Il2Cpp.UIButton>();
        button.tweenTarget = btnObj;
        Il2Cpp.EventDelegate.Set(button.onClick, onClick);
    }
}
