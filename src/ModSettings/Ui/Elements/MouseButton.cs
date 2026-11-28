using System;

using MelonLoader;
using UnityEngine;

namespace ModSettings.Ui;

internal sealed class MouseButton : Element
{
    private static readonly MelonLogger.Instance Logger = new(nameof(MouseButton));

    private readonly Il2Cpp.UILabel? _label;

    public event Action? OnClicked;

    public MouseButton(
        GameObject parent,
        string name,
        string text,
        MouseButtonStyle style,
        int layer
    ) : base(parent, name, layer)
    {
        if (style.Prefab == null)
        {
            Logger.Warning("MouseButtonStyle.Prefab is null.");
            return;
        }

        GameObject spawned = Il2Cpp.NGUITools.AddChild(Root, style.Prefab);
        SetLayerRecursive(spawned, layer);

        _label = spawned.GetComponentInChildren<Il2Cpp.UILabel>(true);
        if (_label != null)
        {
            var localize = _label.GetComponent<Il2Cpp.UILocalize>();
            if (localize != null)
            {
                UnityEngine.Object.Destroy(localize);
            }
        }

        SetText(text);

        var buttons = spawned.GetComponentsInChildren<Il2Cpp.UIButton>(true);
        for (int i = 0; i < buttons.Length; i++)
        {
            Il2Cpp.EventDelegate.Set(buttons[i].onClick, new Action(HandleClick));
        }
    }

    public void SetText(string text)
    {
        if (_label != null)
        {
            _label.text = Il2Cpp.Localization.Get(text);
        }
    }

    private void HandleClick()
    {
        Il2Cpp.GameAudioManager.PlayGUIButtonClick();
        OnClicked?.Invoke();
    }
}
