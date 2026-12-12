using UnityEngine;

using ModSettings.Ui.Models;
using ModSettings.Ui.Styles;
using ModSettings.Ui.Styles.Primitives;

namespace ModSettings.Ui.Elements;

internal sealed class ComboBox : Control<int>
{
    private readonly ChoiceModel _model;
    private readonly Il2Cpp.UILabel _valueLabel;
    private readonly List<Il2Cpp.UIButton> _buttons = [];

    private ComboBox(
        GameObject parent,
        ChoiceModel model,
        ComboBoxStyle style,
        LabelStyle baseValueStyle,
        MenuRepeatTiming repeatTiming,
        int? layer
    ) : base(parent, "ComboBox", model, new MenuInputRepeater(repeatTiming), layer)
    {
        _model = model;
        _model.OnChanged += OnModelChanged;

        _valueLabel = CreateValueLabel(baseValueStyle);
        RefreshLabel();

        CreateArrowButton(
            "Decrease",
            style.LeftArrow,
            style.ArrowButtonColors,
            style.ArrowColliderSize,
            -1
        );

        CreateArrowButton(
            "Increase",
            style.RightArrow,
            style.ArrowButtonColors,
            style.ArrowColliderSize,
            +1
        );
    }

    public static ComboBox? TryCreate(
        GameObject parent,
        IEnumerable<string> items,
        ComboBoxStyle style,
        MenuRepeatTiming repeatTiming,
        int initialIndex = 0,
        int? layer = null
    )
    {
        ArgumentNullException.ThrowIfNull(style);
        ChoiceModel model = new(items, initialIndex);

        if (style.Value is null)
        {
            return null;
        }

        return new ComboBox(
            parent,
            model,
            style,
            style.Value,
            repeatTiming,
            layer
        );
    }

    protected override void OnControlDispose()
    {
        for (int i = 0; i < _buttons.Count; i++)
        {
            Il2Cpp.UIButton button = _buttons[i];
            if (button != null && button.onClick != null)
            {
                button.onClick.Clear();
            }
        }

        _buttons.Clear();
    }

    private void OnModelChanged(int _) => RefreshLabel();

    private void RefreshLabel()
    {
        if (!IsDisposed && _valueLabel != null)
        {
            _valueLabel.text = _model.Selected;
        }
    }

    private Il2Cpp.UILabel CreateValueLabel(LabelStyle baseStyle)
    {
        LabelStyle valueStyle = baseStyle with
        {
            Widget = baseStyle.Widget with
            {
                Pivot = Il2Cpp.UIWidget.Pivot.Center
            }
        };

        Il2Cpp.UILabel label = CreateChild("Value").AddComponent<Il2Cpp.UILabel>();
        valueStyle.ApplyTo(label);

        return label;
    }

    private void CreateArrowButton(
        string name,
        ComboBoxArrowStyle arrow,
        ButtonColorStyle buttonColors,
        Vector2 colliderSize,
        int stepDirection
    )
    {
        if (arrow.Sprite is null)
        {
            return;
        }

        GameObject buttonObject = CreateChild(name);
        buttonObject.transform.localPosition = new Vector3(
            arrow.Offset.x,
            arrow.Offset.y,
            0f
        );

        SpriteStyle spriteStyle = arrow.Sprite with
        {
            Widget = arrow.Sprite.Widget with
            {
                Pivot = Il2Cpp.UIWidget.Pivot.Center
            }
        };

        Il2Cpp.UISprite sprite = buttonObject.AddComponent<Il2Cpp.UISprite>();
        spriteStyle.ApplyTo(sprite);

        BoxCollider collider = buttonObject.AddComponent<BoxCollider>();
        collider.center = Vector3.zero;
        collider.size = new Vector3(
            colliderSize.x,
            colliderSize.y,
            0f
        );

        Il2Cpp.UIButton button = buttonObject.AddComponent<Il2Cpp.UIButton>();
        button.tweenTarget = buttonObject;
        buttonColors.ApplyTo(button);

        Il2Cpp.EventDelegate.Set(
            button.onClick,
            new Action(() => Step(stepDirection))
        );

        _buttons.Add(button);
    }
}
