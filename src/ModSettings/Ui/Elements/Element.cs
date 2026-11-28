using UnityEngine;

namespace ModSettings.Ui;

#pragma warning disable IDE0031

internal abstract class Element(GameObject parent, string name, int layer)
{
    public GameObject Root { get; } = CreateChild(parent, name, layer);
    protected int Layer { get; } = layer;

    public void SetActive(bool active)
    {
        if (Root != null)
        {
            Root.SetActive(active);
        }
    }

    public virtual void Destroy()
    {
        if (Root != null)
        {
            UnityEngine.Object.Destroy(Root);
        }
    }

    protected static GameObject CreateChild(GameObject parent, string name, int layer)
    {
        GameObject child = Il2Cpp.NGUITools.AddChild(parent);
        child.name = name;
        child.layer = layer;
        return child;
    }

    protected static void SetLayerRecursive(GameObject root, int layer)
    {
        if (root != null)
        {
            SetLayerRecursive(root.transform, layer);
        }
    }

    private static void SetLayerRecursive(Transform current, int layer)
    {
        current.gameObject.layer = layer;
        for (int i = 0; i < current.childCount; i++)
        {
            SetLayerRecursive(current.GetChild(i), layer);
        }
    }

    protected static void AnchorFill(Il2Cpp.UIWidget widget, GameObject target)
    {
        widget.SetAnchor(target, -4, -4, 4, 4);
        widget.updateAnchors = Il2Cpp.UIRect.AnchorUpdate.OnEnable;
        widget.ResetAndUpdateAnchors();
    }
}
