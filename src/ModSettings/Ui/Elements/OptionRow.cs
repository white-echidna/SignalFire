using UnityEngine;

using ModSettings.Ui.Styles;
using ModSettings.Ui.Styles.Primitives;

namespace ModSettings.Ui.Elements;

internal abstract class OptionRow : Element
{
    private readonly Control _control;
    private readonly Highlight? _highlight;

    protected OptionRow(
        GameObject root,
        GameObject controlSlot,
        Control control,
        string title,
        OptionRowStyle rowStyle,
        LabelStyle nameStyle
    ) : base(root)
    {
        _control = control;

        _highlight = Highlight.TryCreate(
            Root,
            rowStyle.Highlight,
            rowStyle.HighlightOffset,
            rowStyle.HighlightFade,
            Layer
        );

        CreateHitArea(rowStyle.HitAreaSize);
        CreateLabel(title, nameStyle);

        controlSlot.transform.SetAsLastSibling();
    }

    public static OptionRow<TControl>? TryCreate<TControl>(
        GameObject parent,
        string name,
        string title,
        OptionRowStyle rowStyle,
        Func<GameObject, TControl?> controlFactory,
        int? layer = null
    ) where TControl : Control
    {
        ArgumentNullException.ThrowIfNull(rowStyle);
        ArgumentNullException.ThrowIfNull(controlFactory);

        if (rowStyle.Name is null)
        {
            return null;
        }

        GameObject root = CreateChild(parent, name, layer);
        GameObject controlSlot = CreateChild(root, "ControlSlot", root.layer);
        controlSlot.transform.localPosition = new Vector3(
            rowStyle.ControlOffset.x,
            rowStyle.ControlOffset.y,
            0f
        );

        TControl? control = controlFactory(controlSlot);
        if (control is null)
        {
            Il2Cpp.NGUITools.Destroy(root);
            return null;
        }

        return new OptionRow<TControl>(
            root,
            controlSlot,
            control,
            title,
            rowStyle,
            rowStyle.Name
        );
    }

    public void SetHighlighted(bool highlighted, bool instant = false)
    {
        if (IsDisposed)
        {
            return;
        }

        _highlight?.SetHighlighted(highlighted, instant);
    }

    public void HandleInput(int rawDir, float deltaTime)
    {
        if (IsDisposed)
        {
            return;
        }

        _control.HandleInput(rawDir, deltaTime);
    }

    public void ResetInput()
    {
        if (IsDisposed)
        {
            return;
        }

        _control.ResetInput();
    }

    protected override void OnDispose()
    {
        _highlight?.Dispose();
        _control.Dispose();
    }

    private void CreateHitArea(Vector2Int size)
    {
        GameObject hitArea = CreateChild("HitArea");
        Il2Cpp.UIWidget hitWidget = hitArea.AddComponent<Il2Cpp.UIWidget>();

        // Low depth ensures the row hover collider stays behind interactive control colliders.
        hitWidget.depth = -100;
        hitWidget.rawPivot = Il2Cpp.UIWidget.Pivot.Left;
        hitWidget.SetDimensions(size.x, size.y);

        BoxCollider collider = hitArea.AddComponent<BoxCollider>();
        collider.center = new Vector3(size.x * 0.5f, 0f, 0f);
        collider.size = new Vector3(size.x, size.y, 0f);
    }

    private void CreateLabel(string title, LabelStyle nameStyle)
    {
        GameObject labelObject = CreateChild("Label");
        Il2Cpp.UILabel label = labelObject.AddComponent<Il2Cpp.UILabel>();

        nameStyle.ApplyTo(label);
        label.transform.localPosition = Vector3.zero;
        label.text = title ?? string.Empty;
    }
}

internal sealed class OptionRow<TControl> : OptionRow
    where TControl : Control
{
    public TControl Control { get; }

    internal OptionRow(
        GameObject root,
        GameObject controlSlot,
        TControl control,
        string title,
        OptionRowStyle rowStyle,
        LabelStyle nameStyle
    ) : base(root, controlSlot, control, title, rowStyle, nameStyle)
    {
        Control = control;
    }
}
