using MelonLoader;
using UnityEngine;

using ModSettings.Ui.Styles;

namespace ModSettings.Ui.Elements;

internal sealed class BasicMenu : Element
{
    // TODO: Consider routing through a single shared mod logger.
    private static readonly MelonLogger.Instance Logger = new($"ModSettings.{nameof(BasicMenu)}");

    private readonly Il2Cpp.BasicMenu _menu;
    private readonly BasicMenuStyle _style;

    private BasicMenu(
        GameObject root,
        Il2Cpp.BasicMenu menu,
        BasicMenuStyle style
    ) : base(root)
    {
        _menu = menu;
        _style = style;

        ConfigureMenu();
    }

    public static BasicMenu? TryCreate(
        GameObject parent,
        MonoBehaviour owner,
        BasicMenuStyle style,
        int? layer = null
    )
    {
        ArgumentNullException.ThrowIfNull(style);

        if (owner == null)
        {
            throw new ArgumentNullException(nameof(owner));
        }

        if (style.Prefab == null)
        {
            Logger.Warning("BasicMenuStyle.Prefab is null.");
            return null;
        }

        GameObject root = CreateChild(parent, "MenuRoot", layer);
        Il2Cpp.BasicMenu? menu = Il2Cpp.BasicMenu.InstantiateMenu(
            style.Prefab,
            root,
            parent,
            owner
        );

        if (menu == null)
        {
            Logger.Warning("BasicMenu.InstantiateMenu returned null.");
            Il2Cpp.NGUITools.Destroy(root);
            return null;
        }

        return new BasicMenu(root, menu, style);
    }

    public void AddItem(
        string id,
        string title,
        string? description,
        string? secondaryText,
        Action onClick
    )
    {
        if (IsDisposed || _menu == null)
        {
            return;
        }

        int index = _menu.GetItemCount();

        _menu.AddItem(
            id,
            index,
            index,
            title,
            description ?? string.Empty,
            secondaryText ?? string.Empty,
            onClick,
            _style.Colors.Normal,
            _style.Colors.Selected
        );
    }

    public void Refresh()
    {
        if (IsDisposed || _menu == null)
        {
            return;
        }

        _menu.Refresh();
        _menu.RefreshScrollbarSettings();
    }

    public void Show()
    {
        if (IsDisposed || _menu == null)
        {
            return;
        }

        _menu.Enable(true);
        _menu.SetFocused(true);

        Refresh();
    }

    public void Hide()
    {
        if (IsDisposed || _menu == null)
        {
            return;
        }

        // Do not call _menu.Enable(false): BasicMenu tears down its item views on disable,
        // while tab visibility is already managed by Panel_OptionsMenu.SetTabActive().
        _menu.SetFocused(false);
    }

    public void Update()
    {
        if (IsDisposed || _menu == null)
        {
            return;
        }

        _menu.ManualUpdate();
    }

    protected override void OnDispose()
    {
        if (_menu != null)
        {
            _menu.Reset();
        }
    }

    private void ConfigureMenu()
    {
        SetLayerRecursive(_menu.gameObject, Layer);

        if (_menu.m_TitleGroup != null)
        {
            _menu.m_TitleGroup.SetActive(false);
        }

        _menu.EnableCommonBackground(false);

        if (_menu.m_MainMenuBackgroundObject != null)
        {
            _menu.m_MainMenuBackgroundObject.SetActive(false);
        }

        if (_menu.m_LeftAlignBackgroundObject != null)
        {
            _menu.m_LeftAlignBackgroundObject.SetActive(true);
        }

        _menu.EnableBackButton(false);
        _menu.EnableBackHomeButton(false);
        _menu.EnableConfirm(false, null);
        _menu.SetBackAction(null);

        _menu.m_CanScroll = true;
        _menu.Reset();
    }
}
