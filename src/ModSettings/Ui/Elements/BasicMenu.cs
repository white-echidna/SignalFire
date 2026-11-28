using System;

using MelonLoader;
using UnityEngine;

namespace ModSettings.Ui;

#pragma warning disable IDE0031

internal sealed class BasicMenu : Element
{
    private static readonly MelonLogger.Instance Logger = new(nameof(BasicMenu));

    private readonly Il2Cpp.BasicMenu? _menu;
    private readonly BasicMenuStyle _style;

    public BasicMenu(GameObject parent, MonoBehaviour owner, BasicMenuStyle style, int layer)
        : base(parent, "MenuRoot", layer)
    {
        _style = style;

        if (style.Prefab == null)
        {
            Logger.Warning("BasicMenuStyle.Prefab is null.");
            return;
        }

        _menu = Il2Cpp.BasicMenu.InstantiateMenu(style.Prefab, Root, parent, owner);
        if (_menu == null)
        {
            Logger.Warning("BasicMenu.InstantiateMenu returned null.");
            return;
        }

        SetLayerRecursive(_menu.gameObject, layer);

        if (_menu.m_TitleGroup != null)
        {
            _menu.m_TitleGroup.SetActive(false);
        }

        _menu.EnableCommonBackground(false);
        if (_menu.m_CommonBackgroundObject != null)
        {
            _menu.m_CommonBackgroundObject.SetActive(false);
        }

        if (_menu.m_MainMenuBackgroundObject != null)
        {
            _menu.m_MainMenuBackgroundObject.SetActive(false);
        }

        if (_menu.m_LeftAlignBackgroundObject != null)
        {
            _menu.m_LeftAlignBackgroundObject.SetActive(true);
        }

        _menu.EnableBackButton(false);
        _menu.EnableConfirm(false, null);
        _menu.SetBackAction(null);

        _menu.m_CanScroll = true;
        _menu.Reset();
    }

    public void AddItem(
        string id,
        string title,
        string? description,
        string? secondaryText,
        Action onClick
    )
    {
        if (_menu == null)
        {
            return;
        }

        int index = _menu.GetItemCount();
        _menu.AddItem(
            id,
            index,
            index,
            Il2Cpp.Localization.Get(title),
            description != null ? Il2Cpp.Localization.Get(description) : string.Empty,
            secondaryText,
            onClick,
            _style.Colors.Normal,
            _style.Colors.Selected
        );
    }

    public void Refresh()
    {
        if (_menu != null)
        {
            _menu.Refresh();
            _menu.RefreshScrollbarSettings();
        }
    }

    public void Show()
    {
        if (_menu != null)
        {
            _menu.Enable(true);
        }
    }

    public void Update()
    {
        if (_menu != null)
        {
            _menu.ManualUpdate();
        }
    }
}
