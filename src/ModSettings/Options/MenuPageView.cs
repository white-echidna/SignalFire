using System;
using System.Collections.Generic;

using UnityEngine;

using ModSettings.Specs;
using ModSettings.Ui;

namespace ModSettings.Options;

internal abstract class PageView(PageNode spec, GameObject tabObject)
{
    public PageNode Spec { get; } = spec;
    public GameObject TabObject { get; } = tabObject;

    public virtual void OnShow() { }
    public virtual void OnHide() { }
    public virtual void OnUpdate() { }
    public virtual bool OnConfirm() => false;

    public void Destroy(Il2Cpp.Panel_OptionsMenu options)
    {
        OnHide();
        if (TabObject != null)
        {
            TabObject.SetActive(false);
            if (options != null && options.m_Tabs != null)
            {
                options.m_Tabs.Remove(TabObject);
            }
            UnityEngine.Object.Destroy(TabObject);
        }
    }
}

internal sealed class MenuPageView : PageView
{
    private readonly BasicMenu _menu;

    public MenuPageView(
        MenuPageSpec spec,
        Il2Cpp.Panel_OptionsMenu options,
        Theme theme,
        IReadOnlyList<string> breadcrumbPath,
        Action<PageNode> onNavigate
    ) : base(spec, CreateTabObject(spec.Id, options, theme))
    {
        _ = new Background(
            TabObject,
            options.gameObject,
            theme.Background,
            theme.UILayer
        );

        _ = new Breadcrumbs(
            TabObject,
            GetOptionsHeaderLabel(options),
            theme.Breadcrumbs, theme.UILayer,
            breadcrumbPath
        );

        _menu = new BasicMenu(
            TabObject,
            options,
            theme.BasicMenu,
            theme.UILayer
        );

        for (int i = 0; i < spec.Items.Count; i++)
        {
            MenuItemSpec item = spec.Items[i];
            _menu.AddItem(item.Id, item.Title, item.Description, item.SecondaryText, () =>
            {
                Il2Cpp.GameAudioManager.PlayGUIButtonClick();
                item.OnClick?.Invoke();
                if (item.TargetPage != null)
                {
                    onNavigate(item.TargetPage);
                }
            });
        }

        _menu.Refresh();
    }

    public override void OnShow() => _menu.Show();
    public override void OnUpdate() => _menu.Update();

    private static Il2Cpp.UILabel? GetOptionsHeaderLabel(Il2Cpp.Panel_OptionsMenu options)
    {
        if (options.m_MainMenuItem_OptionsHeader == null)
        {
            return null;
        }

        return options.m_MainMenuItem_OptionsHeader.GetComponent<Il2Cpp.UILabel>();
    }

    private static GameObject CreateTabObject(string id, Il2Cpp.Panel_OptionsMenu options, Theme theme)
    {
        GameObject pagesParent = options.m_MainTab.transform.parent.gameObject;
        GameObject tab = Il2Cpp.NGUITools.AddChild(pagesParent);
        tab.name = $"ModOptionsTab_{id}";
        tab.layer = theme.UILayer;
        tab.SetActive(false);
        options.m_Tabs.Add(tab);
        return tab;
    }
}
