using UnityEngine;

namespace ModSettings.Ui.Elements;

internal abstract class Element : IDisposable
{
    public GameObject Root { get; }
    public bool IsDisposed { get; private set; }
    protected int Layer { get; }

    // --- Constructors ---

    protected Element(GameObject root)
    {
        if (root == null)
        {
            throw new ArgumentNullException(nameof(root));
        }

        Root = root;
        Layer = root.layer;
    }

    protected Element(GameObject parent, string name, int? layer = null)
        : this(CreateChild(parent, name, layer))
    {
    }

    // --- Dispose ---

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
            if (Root != null)
            {
                Il2Cpp.NGUITools.Destroy(Root);
            }
        }
    }

    protected virtual void OnDispose() { }

    // --- Modifiers ---

    public void SetActive(bool active)
    {
        if (IsDisposed || Root == null || Root.activeSelf == active)
        {
            return;
        }

        Root.SetActive(active);
    }

    protected GameObject CreateChild(string name)
        => CreateChild(Root, name, Layer);

    protected GameObject CreateChild(GameObject parent, string name)
        => CreateChild(parent, name, Layer);

    protected static GameObject CreateChild(GameObject parent, string name, int? layer = null)
    {
        if (parent == null)
        {
            throw new ArgumentNullException(nameof(parent));
        }

        GameObject child = Il2Cpp.NGUITools.AddChild(parent);
        child.name = name;
        child.layer = layer ?? parent.layer;

        return child;
    }

    protected static void SetLayerRecursive(GameObject? root, int layer)
    {
        if (root != null)
        {
            Il2Cpp.NGUITools.SetLayer(root, layer);
        }
    }
}
