using UnityEngine;

using ModSettings.Specs;

using ModSettings.Ui;
using ModSettings.Ui.Elements;
using ModSettings.Ui.Styles;

namespace ModSettings.Options;

internal abstract class PageView : IDisposable
{
    private readonly Background _background;
    private readonly Breadcrumbs? _breadcrumbs;

    public PageSpec Spec { get; }
    public GameObject TabObject { get; }
    public bool IsDisposed { get; private set; }

    protected Il2Cpp.Panel_OptionsMenu Options { get; }

    protected PageView(
        PageSpec spec,
        GameObject tabObject,
        Il2Cpp.Panel_OptionsMenu options,
        BackgroundStyle backgroundStyle,
        Theme theme,
        IReadOnlyList<string> breadcrumbPath
    )
    {
        Spec = spec;
        TabObject = tabObject;
        Options = options;

        _background = new Background(
            TabObject,
            options.gameObject,
            backgroundStyle,
            theme.UILayer
        );

        _breadcrumbs = Breadcrumbs.TryCreate(
            TabObject,
            GetOptionsHeaderLabel(options),
            theme.Breadcrumbs,
            breadcrumbPath,
            theme.UILayer
        );
    }

    public virtual void OnShow()
    {
        if (IsDisposed)
        {
            return;
        }

        _background.Refresh();
        _breadcrumbs?.Refresh();
    }

    public virtual void OnHide() { }
    public virtual void OnUpdate() { }
    public virtual bool OnConfirm() => false;

    public void Dispose()
    {
        if (IsDisposed)
        {
            return;
        }

        IsDisposed = true;

        try
        {
            OnDispose();
        }
        finally
        {
            _breadcrumbs?.Dispose();
            _background.Dispose();
            DestroyTabObject(TabObject, Options);
        }
    }

    protected virtual void OnDispose() { }

    protected static Il2Cpp.UILabel? GetOptionsHeaderLabel(Il2Cpp.Panel_OptionsMenu options)
    {
        if (options == null || options.m_MainMenuItem_OptionsHeader == null)
        {
            return null;
        }

        return options.m_MainMenuItem_OptionsHeader.GetComponent<Il2Cpp.UILabel>();
    }

    protected static GameObject? CreateTabObject(
        string id,
        Il2Cpp.Panel_OptionsMenu options,
        int layer
    )
    {
        if (options == null
            || options.m_MainTab == null
            || options.m_MainTab.transform.parent == null)
        {
            return null;
        }

        GameObject pagesParent = options.m_MainTab.transform.parent.gameObject;
        GameObject tab = Il2Cpp.NGUITools.AddChild(pagesParent);
        tab.name = $"ModOptionsTab_{id}";
        tab.layer = layer;
        tab.SetActive(false);

        options.m_Tabs?.Add(tab);
        return tab;
    }

    protected static void DestroyTabObject(
        GameObject tab,
        Il2Cpp.Panel_OptionsMenu options
    )
    {
        if (options != null && tab != null)
        {
            options.m_Tabs?.Remove(tab);
        }

        if (tab != null)
        {
            tab.SetActive(false);
            Il2Cpp.NGUITools.Destroy(tab);
        }
    }
}
