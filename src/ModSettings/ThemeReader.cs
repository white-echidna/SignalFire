using System.Collections.Generic;

using Il2CppInterop.Runtime;

using MelonLoader;
using UnityEngine;

using ModSettings.Ui;

namespace ModSettings;

#pragma warning disable IDE0031

internal static class ThemeReader
{
    private static readonly MelonLogger.Instance Logger = new(nameof(ThemeReader));

    public static Theme Read(Il2Cpp.Panel_OptionsMenu options)
    {
        if (options == null)
        {
            Logger.Warning("Panel_OptionsMenu is null. Returning empty theme.");
            return Theme.Empty;
        }

        BasicMenuStyle basicMenu = ReadBasicMenu(Il2Cpp.InterfaceManager.s_BasicMenuPrefab);
        BackgroundStyle background = basicMenu.Background ?? BackgroundStyle.Empty;
        BreadcrumbsStyle breadcrumbs = ReadBreadcrumbs(options);
        OptionListStyle optionList = ReadOptionList(options, basicMenu.Title);
        ComboBoxStyle comboBox = ReadComboBox(options.m_ShadowsPopupList);
        SliderStyle slider = ReadSlider(options.m_FieldOfViewSlider, optionList.Row.ControlCenterX);

        return new Theme(
            UILayer: options.gameObject.layer,
            BasicMenu: basicMenu,
            Background: background,
            Breadcrumbs: breadcrumbs,
            OptionList: optionList,
            ComboBox: comboBox,
            Slider: slider
        );
    }

    private static BasicMenuStyle ReadBasicMenu(GameObject? basicMenuPrefab)
    {
        if (basicMenuPrefab == null)
        {
            Logger.Warning("BasicMenuPrefab is null.");
            return BasicMenuStyle.Empty;
        }

        Il2Cpp.BasicMenu? basicMenu = basicMenuPrefab.GetComponent<Il2Cpp.BasicMenu>();
        if (basicMenu == null)
        {
            Logger.Warning("BasicMenu component is missing on BasicMenuPrefab.");
            return BasicMenuStyle.Empty with { Prefab = basicMenuPrefab };
        }

        var colors = new MenuItemPalette(
            Normal: basicMenu.m_ButtonTextColor_Normal,
            Selected: basicMenu.m_ButtonTextColor_Selected,
            Hover: basicMenu.m_ButtonTextColor_Hover,
            Disabled: basicMenu.m_ButtonTextColor_Disabled
        );

        LabelStyle? title = basicMenu.m_TitleLabel != null
            ? LabelStyle.From(basicMenu.m_TitleLabel)
            : null;
        if (title == null)
        {
            Logger.Warning("BasicMenu.m_TitleLabel is null.");
        }

        LabelStyle? subtitle = basicMenu.m_TitleHeaderLabel != null
            ? LabelStyle.From(basicMenu.m_TitleHeaderLabel)
            : null;
        if (subtitle == null)
        {
            Logger.Warning("BasicMenu.m_TitleHeaderLabel is null.");
        }

        BackgroundStyle background = ReadBackground(basicMenu.m_CommonBackgroundObject);
        MouseButtonStyle mouseButton = ReadMouseButton(basicMenu);

        return new BasicMenuStyle(
            Prefab: basicMenuPrefab,
            Colors: colors,
            Title: title,
            Subtitle: subtitle,
            Background: background,
            MouseButton: mouseButton
        );
    }

    private static BackgroundStyle ReadBackground(GameObject? commonBackground)
    {
        if (commonBackground == null)
        {
            Logger.Warning("CommonBackgroundObject is null.");
            return BackgroundStyle.Empty;
        }

        var sprites = commonBackground.GetComponentsInChildren<Il2Cpp.UISprite>(true);
        if (sprites.Length == 0)
        {
            Logger.Warning("No UISprite components found in CommonBackgroundObject.");
            return BackgroundStyle.Empty;
        }

        var layers = new List<BackgroundLayer>(sprites.Length);
        for (int i = 0; i < sprites.Length; i++)
        {
            layers.Add(new BackgroundLayer(
                Sprite: SpriteStyle.From(sprites[i]),
                IsFullscreen: true
            ));
        }

        return new BackgroundStyle(layers);
    }

    private static MouseButtonStyle ReadMouseButton(Il2Cpp.BasicMenu basicMenu)
    {
        var spawner = basicMenu.GetComponentInChildren<Il2Cpp.GenericButtonMouseSpawner>(true);
        GameObject? prefab = spawner != null ? spawner.m_Prefab : null;

        if (prefab == null)
        {
            Logger.Warning("GenericButtonMouseSpawner.m_Prefab was not found on BasicMenu.");
        }

        return new MouseButtonStyle(prefab);
    }

    private static BreadcrumbsStyle ReadBreadcrumbs(Il2Cpp.Panel_OptionsMenu options)
    {
        if (options.m_VisualsTab == null || options.m_VisualsMenu == null)
        {
            Logger.Warning("Panel_OptionsMenu.m_VisualsTab or m_VisualsMenu is null.");
            return BreadcrumbsStyle.Empty;
        }

        Transform menuTransform = options.m_VisualsMenu.transform;

        Il2Cpp.UILabel? foundLabel = null;
        Il2Cpp.UISprite? foundArrow = null;

        var labels = options.m_VisualsTab.GetComponentsInChildren<Il2Cpp.UILabel>(true);
        for (int i = 0; i < labels.Length; i++)
        {
            if (!labels[i].transform.IsChildOf(menuTransform))
            {
                foundLabel = labels[i];
                break;
            }
        }

        var sprites = options.m_VisualsTab.GetComponentsInChildren<Il2Cpp.UISprite>(true);
        for (int i = 0; i < sprites.Length; i++)
        {
            if (!sprites[i].transform.IsChildOf(menuTransform))
            {
                foundArrow = sprites[i];
                break;
            }
        }

        if (foundLabel == null)
        {
            Logger.Warning("Breadcrumb UILabel was not found in m_VisualsTab.");
        }
        if (foundArrow == null)
        {
            Logger.Warning("Breadcrumb arrow UISprite was not found in m_VisualsTab.");
        }

        float gap = BreadcrumbsStyle.Empty.Gap;
        if (foundArrow != null && foundLabel != null)
        {
            float arrowRightX = foundArrow.transform.localPosition.x + foundArrow.localCorners[2].x;
            float labelLeftX = foundLabel.transform.localPosition.x + foundLabel.localCorners[0].x;
            gap = Mathf.Max(0f, labelLeftX - arrowRightX);
        }

        return new BreadcrumbsStyle(
            Label: foundLabel != null ? LabelStyle.From(foundLabel) : null,
            Arrow: foundArrow != null ? SpriteStyle.From(foundArrow) : null,
            Gap: gap
        );
    }

    private static OptionListStyle ReadOptionList(Il2Cpp.Panel_OptionsMenu options, LabelStyle? titleStyle)
    {
        OptionRowStyle row = ReadOptionRow(options.m_ShadowsPopupList);
        OptionDescriptionStyle description = ReadOptionDescription(options);
        ScrollbarStyle scrollbar = ReadScrollbar();

        LabelStyle? sectionHeader = row.Name != null && titleStyle != null
            ? row.Name with
            {
                Color = titleStyle.Color,
                OverflowMethod = Il2Cpp.UILabel.Overflow.ResizeFreely
            }
            : row.Name;

        float rowSpacing = options.m_MenuItemSpacing > 0f
            ? options.m_MenuItemSpacing
            : OptionListStyle.Empty.RowSpacing;

        return new OptionListStyle(
            Row: row,
            Description: description,
            Scrollbar: scrollbar,
            SectionHeader: sectionHeader,
            RowSpacing: rowSpacing
        );
    }

    private static OptionRowStyle ReadOptionRow(Il2Cpp.ConsoleComboBox? sample)
    {
        if (sample == null)
        {
            Logger.Warning("Sample ConsoleComboBox (m_ShadowsPopupList) is null.");
            return OptionRowStyle.Empty;
        }

        Il2Cpp.UILabel? nameLabel = sample.m_LableName;
        Il2Cpp.UILabel? valueLabel = sample.m_LableValue;

        LabelStyle? name = nameLabel != null ? LabelStyle.From(nameLabel) : null;
        if (name == null)
        {
            Logger.Warning("ConsoleComboBox.m_LableName is null.");
        }

        Il2Cpp.UISprite? bgSprite = sample.m_Background != null
            ? sample.m_Background.GetComponent<Il2Cpp.UISprite>()
            : null;
        SpriteStyle? highlight = bgSprite != null ? SpriteStyle.From(bgSprite) : null;
        if (highlight == null)
        {
            Logger.Warning("ConsoleComboBox.m_Background UISprite is null.");
        }

        Vector3 highlightOffset = sample.m_Background != null && nameLabel != null
            ? sample.m_Background.transform.localPosition - nameLabel.transform.localPosition
            : new Vector3(800f, 2f, 0f);

        float controlCenterX = nameLabel != null && valueLabel != null
            ? valueLabel.transform.localPosition.x - nameLabel.transform.localPosition.x
            : OptionRowStyle.Empty.ControlCenterX;

        float arrowHalfSpread = sample.m_ButtonDecrease != null && sample.m_ButtonIncrease != null
            ? Mathf.Abs(sample.m_ButtonIncrease.transform.localPosition.x
                - sample.m_ButtonDecrease.transform.localPosition.x) * 0.5f
            : ComboBoxStyle.Empty.ArrowHalfSpreadX;

        Il2Cpp.UISprite? leftSprite = sample.m_ButtonDecrease != null
            ? sample.m_ButtonDecrease.GetComponentInChildren<Il2Cpp.UISprite>(true)
            : null;
        int arrowWidth = leftSprite != null ? leftSprite.width : 32;

        if (name != null)
        {
            int safeWidth = Mathf.Max(100, (int)(controlCenterX - arrowHalfSpread - arrowWidth));
            int safeHeight = Mathf.Max(name.Height, name.FontSize.Cyrillic + 4);
            name = name with
            {
                Width = Mathf.Min(name.Width, safeWidth),
                Height = safeHeight,
                OverflowMethod = Il2Cpp.UILabel.Overflow.ShrinkContent
            };
        }

        return new OptionRowStyle(name, highlight, highlightOffset, controlCenterX);
    }

    private static OptionDescriptionStyle ReadOptionDescription(Il2Cpp.Panel_OptionsMenu options)
    {
        LabelStyle? label = options.m_OptionDescriptionLabel != null
            ? LabelStyle.From(options.m_OptionDescriptionLabel)
            : null;

        if (label == null)
        {
            Logger.Warning("Panel_OptionsMenu.m_OptionDescriptionLabel is null.");
        }

        float offsetX = options.m_DescriptionLabelHorizontalPosition != 0f
            ? options.m_DescriptionLabelHorizontalPosition
            : OptionDescriptionStyle.Empty.OffsetX;

        return new OptionDescriptionStyle(label, offsetX);
    }

    private static ScrollbarStyle ReadScrollbar()
    {
        var objects = Resources.FindObjectsOfTypeAll(Il2CppType.Of<Il2Cpp.GenericScrollbarSpawner>());
        for (int i = 0; i < objects.Length; i++)
        {
            var spawner = objects[i].TryCast<Il2Cpp.GenericScrollbarSpawner>();
            if (spawner != null && spawner.m_Prefab != null)
            {
                return new ScrollbarStyle(spawner.m_Prefab);
            }
        }

        Logger.Warning("GenericScrollbarSpawner.m_Prefab was not found in memory.");
        return ScrollbarStyle.Empty;
    }

    private static ComboBoxStyle ReadComboBox(Il2Cpp.ConsoleComboBox? comboBox)
    {
        if (comboBox == null)
        {
            return ComboBoxStyle.Empty;
        }

        LabelStyle? value = comboBox.m_LableValue != null
            ? LabelStyle.From(comboBox.m_LableValue)
            : null;
        if (value == null)
        {
            Logger.Warning("ConsoleComboBox.m_LableValue is null.");
        }

        Il2Cpp.UISprite? leftSprite = comboBox.m_ButtonDecrease != null
            ? comboBox.m_ButtonDecrease.GetComponentInChildren<Il2Cpp.UISprite>(true)
            : null;
        Il2Cpp.UISprite? rightSprite = comboBox.m_ButtonIncrease != null
            ? comboBox.m_ButtonIncrease.GetComponentInChildren<Il2Cpp.UISprite>(true)
            : null;

        SpriteStyle? arrowLeft = leftSprite != null ? SpriteStyle.From(leftSprite) : null;
        SpriteStyle? arrowRight = rightSprite != null ? SpriteStyle.From(rightSprite) : null;

        if (arrowLeft == null) Logger.Warning("ConsoleComboBox.m_ButtonDecrease UISprite is null.");
        if (arrowRight == null) Logger.Warning("ConsoleComboBox.m_ButtonIncrease UISprite is null.");

        float arrowHalfSpreadX = ComboBoxStyle.Empty.ArrowHalfSpreadX;
        if (comboBox.m_ButtonDecrease != null && comboBox.m_ButtonIncrease != null)
        {
            float leftX = comboBox.m_ButtonDecrease.transform.localPosition.x;
            float rightX = comboBox.m_ButtonIncrease.transform.localPosition.x;
            arrowHalfSpreadX = Mathf.Abs(leftX - rightX) * 0.5f;
        }

        if (value != null)
        {
            int arrowWidth = arrowLeft?.Width ?? 32;
            int safeWidth = Mathf.Max(60, (int)(arrowHalfSpreadX * 2f - arrowWidth * 1.5f));
            int safeHeight = Mathf.Max(value.Height, value.FontSize.Cyrillic + 4);
            value = value with
            {
                Width = Mathf.Min(value.Width, safeWidth),
                Height = safeHeight,
                OverflowMethod = Il2Cpp.UILabel.Overflow.ShrinkContent
            };
        }

        return new ComboBoxStyle(value, arrowLeft, arrowRight, arrowHalfSpreadX);
    }

    private static SliderStyle ReadSlider(Il2Cpp.ConsoleSlider? slider, float rowControlCenterX)
    {
        if (slider == null)
        {
            Logger.Warning("Panel_OptionsMenu.m_FieldOfViewSlider is null.");
            return SliderStyle.Empty;
        }

        GameObject? holder = slider.m_SliderObject;
        Il2Cpp.GenericSliderSpawner? spawner = holder != null
            ? holder.GetComponent<Il2Cpp.GenericSliderSpawner>()
            : null;

        GameObject? prefab = spawner != null ? spawner.m_Prefab : null;
        if (prefab == null)
        {
            Logger.Warning("GenericSliderSpawner.m_Prefab is missing on ConsoleSlider.");
        }

        float offsetX = SliderStyle.Empty.OffsetX;
        if (holder != null && slider.m_LableName != null)
        {
            offsetX = holder.transform.localPosition.x
                    - slider.m_LableName.transform.localPosition.x
                    - rowControlCenterX;
        }

        return new SliderStyle(prefab, offsetX);
    }
}
