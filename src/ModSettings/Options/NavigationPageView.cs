using UnityEngine;

using ModSettings.Specs;
using ModSettings.Ui;
using ModSettings.Ui.Elements;

namespace ModSettings.Options;

internal sealed class NavigationPageView : PageView
{
    private readonly BasicMenu _menu;

    private NavigationPageView(
        NavigationPageSpec spec,
        GameObject tabObject,
        BasicMenu menu,
        Il2Cpp.Panel_OptionsMenu options,
        Theme theme,
        IReadOnlyList<string> breadcrumbPath,
        Action<PageSpec> onNavigate
    ) : base(spec, tabObject, options, theme.Background, theme, breadcrumbPath)
    {
        _menu = menu;
        _menu.Root.transform.SetAsLastSibling();

        PopulateItems(spec.Items, onNavigate);
        _menu.Refresh();
    }

    public static NavigationPageView? TryCreate(
        NavigationPageSpec spec,
        Il2Cpp.Panel_OptionsMenu options,
        Theme theme,
        IReadOnlyList<string> breadcrumbPath,
        Action<PageSpec> onNavigate
    )
    {
        ArgumentNullException.ThrowIfNull(spec);
        ArgumentNullException.ThrowIfNull(theme);
        ArgumentNullException.ThrowIfNull(breadcrumbPath);
        ArgumentNullException.ThrowIfNull(onNavigate);

        if (options == null)
        {
            return null;
        }

        GameObject? tab = CreateTabObject(spec.Id, options, theme.UILayer);
        if (tab == null)
        {
            return null;
        }

        BasicMenu? menu = BasicMenu.TryCreate(
            tab,
            options,
            theme.BasicMenu,
            theme.UILayer
        );

        if (menu is null)
        {
            DestroyTabObject(tab, options);
            return null;
        }

        return new NavigationPageView(
            spec,
            tab,
            menu,
            options,
            theme,
            breadcrumbPath,
            onNavigate
        );
    }

    public override void OnShow()
    {
        if (IsDisposed)
        {
            return;
        }

        base.OnShow();
        _menu.Show();
    }

    public override void OnHide()
    {
        if (IsDisposed)
        {
            return;
        }

        _menu.Hide();
    }

    public override void OnUpdate()
    {
        if (IsDisposed)
        {
            return;
        }

        _menu.Update();
    }

    protected override void OnDispose()
    {
        _menu.Dispose();
    }

    private void PopulateItems(IReadOnlyList<MenuItemSpec> items, Action<PageSpec> onNavigate)
    {
        for (int i = 0; i < items.Count; i++)
        {
            MenuItemSpec item = items[i];

            _menu.AddItem(
                item.Id,
                item.Title,
                item.Description,
                item.SecondaryText,
                () =>
                {
                    Il2Cpp.GameAudioManager.PlayGUIButtonClick();
                    item.OnClick?.Invoke();

                    if (item.TargetPage is not null)
                    {
                        onNavigate(item.TargetPage);
                    }
                }
            );
        }
    }
}
