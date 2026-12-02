using UnityEngine;

using ModSettings.Specs;

namespace ModSettings.Options;

internal abstract class PageView(PageNode spec, GameObject? tabObject) : IDisposable
{
    private bool _disposed;

    public PageNode Spec { get; } = spec;
    public GameObject? TabObject { get; } = tabObject;

    public virtual void OnShow() { }
    public virtual void OnHide() { }
    public virtual void OnUpdate() { }
    public virtual bool OnConfirm() => false;

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
        {
            return;
        }

        if (disposing)
        {
            if (TabObject != null)
            {
                TabObject.SetActive(false);
                Il2Cpp.NGUITools.Destroy(TabObject);
            }
        }

        _disposed = true;
    }

    protected static Il2Cpp.UILabel? GetOptionsHeaderLabel(Il2Cpp.Panel_OptionsMenu options)
    {
        if (options.m_MainMenuItem_OptionsHeader == null)
        {
            return null;
        }

        return options.m_MainMenuItem_OptionsHeader.GetComponent<Il2Cpp.UILabel>();
    }

    protected static GameObject? CreateTabObject(string id, Il2Cpp.Panel_OptionsMenu options, int layer)
    {
        if (options.m_MainTab == null || options.m_MainTab.transform.parent == null)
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
}
