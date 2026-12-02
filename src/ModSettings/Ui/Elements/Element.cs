using UnityEngine;

namespace ModSettings.Ui.Elements;

internal abstract class Element(
    GameObject parent,
    string name,
    int layer
) : IDisposable
{
    private bool _disposed;

    public GameObject Root { get; } = CreateChild(parent, name, layer);
    protected int Layer { get; } = layer;

    public void SetActive(bool active)
    {
        if (Root != null && Root.activeSelf != active)
        {
            Root.SetActive(active);
        }
    }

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

        if (disposing && Root != null)
        {
            Il2Cpp.NGUITools.Destroy(Root);
        }

        _disposed = true;
    }

    protected static GameObject CreateChild(GameObject parent, string name, int layer)
    {
        GameObject child = Il2Cpp.NGUITools.AddChild(parent);
        child.name = name;
        child.layer = layer;
        return child;
    }

    protected static void SetLayerRecursive(GameObject? root, int layer)
    {
        if (root != null)
        {
            Il2Cpp.NGUITools.SetLayer(root, layer);
        }
    }

    protected static void AnchorFill(
        Il2Cpp.UIWidget widget,
        GameObject target,
        Vector2Int bleed = default
    )
    {
        widget.SetAnchor(target, -bleed.x, -bleed.y, bleed.x, bleed.y);
        widget.updateAnchors = Il2Cpp.UIRect.AnchorUpdate.OnEnable;
        widget.ResetAndUpdateAnchors();
    }
}
