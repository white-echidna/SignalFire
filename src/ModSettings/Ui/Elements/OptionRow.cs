using System;
using UnityEngine;

namespace ModSettings.Ui;

internal abstract class OptionRow : Element
{
    public Il2Cpp.UILabel NameLabel { get; }
    public GameObject? HighlightObject { get; }
    protected GameObject ControlSlot { get; }

    protected OptionRow(
        GameObject parent,
        string name,
        string title,
        OptionRowStyle rowStyle,
        int layer
    ) : base(parent, name, layer)
    {
        if (rowStyle.Highlight != null)
        {
            GameObject backgroundObject = CreateChild(Root, "Highlight", layer);
            Il2Cpp.UISprite backgroundSprite = backgroundObject.AddComponent<Il2Cpp.UISprite>();
            rowStyle.Highlight.ApplyTo(backgroundSprite);
            backgroundObject.transform.localPosition = rowStyle.HighlightOffset;
            backgroundObject.SetActive(false);
            HighlightObject = backgroundObject;
        }

        GameObject labelObject = CreateChild(Root, "Label", layer);
        NameLabel = labelObject.AddComponent<Il2Cpp.UILabel>();
        rowStyle.Name?.ApplyTo(NameLabel);
        NameLabel.text = Il2Cpp.Localization.Get(title);

        ControlSlot = CreateChild(Root, "ControlSlot", layer);
        ControlSlot.transform.localPosition = new Vector3(rowStyle.ControlCenterX, 0f, 0f);
    }

    public void SetHighlighted(bool highlighted)
    {
        if (HighlightObject != null)
        {
            HighlightObject.SetActive(highlighted);
        }
    }

    public static OptionRow<ComboBox> From(
        GameObject parent,
        string id,
        string title,
        OptionRowStyle rowStyle,
        ComboBoxStyle comboBoxStyle,
        int layer
    )
    {
        return new OptionRow<ComboBox>(
            parent,
            $"Row_{id}",
            title,
            rowStyle,
            layer,
            slot => new ComboBox(slot, comboBoxStyle, layer)
        );
    }

    public static OptionRow<Slider> From(
        GameObject parent,
        string id,
        string title,
        OptionRowStyle rowStyle,
        SliderStyle sliderStyle,
        int layer
    )
    {
        return new OptionRow<Slider>(
            parent,
            $"Row_{id}",
            title,
            rowStyle,
            layer,
            slot => new Slider(slot, sliderStyle, layer)
        );
    }
}

internal sealed class OptionRow<TControl> : OptionRow
    where TControl : Element
{
    public TControl Control { get; }

    internal OptionRow(
        GameObject parent,
        string name,
        string title,
        OptionRowStyle rowStyle,
        int layer,
        Func<GameObject, TControl> controlFactory
    ) : base(parent, name, title, rowStyle, layer)
    {
        Control = controlFactory(ControlSlot);
    }
}
