using MelonLoader;
using UnityEngine;

using ModSettings.Ui;
using ModSettings.Ui.Styles;
using ModSettings.Ui.Styles.Primitives;

namespace ModSettings;

internal static class ThemeReader
{
    private static readonly MelonLogger.Instance Logger = new(nameof(ThemeReader));

    private const int DefaultArrowWidth = 32;
    private const float SectionHeaderRightMargin = 32f;

    public static Theme Read(Il2Cpp.Panel_OptionsMenu options)
    {
        if (options == null)
        {
            Logger.Warning("Panel_OptionsMenu is null. Returning default theme.");
            return Theme.Default;
        }

        GameObject? basicMenuPrefab = Il2Cpp.InterfaceManager.s_BasicMenuPrefab;
        Il2Cpp.BasicMenu? basicMenuComponent = basicMenuPrefab != null
            ? basicMenuPrefab.GetComponent<Il2Cpp.BasicMenu>()
            : null;

        BasicMenuStyle basicMenu = BasicMenuStyle.From(basicMenuPrefab, basicMenuComponent);

        BackgroundStyle background = basicMenuComponent != null
            ? ReadBackground(basicMenuComponent.m_CommonBackgroundObject)
            : BackgroundStyle.Default;

        LabelStyle? titleStyle = (basicMenuComponent != null && basicMenuComponent.m_TitleLabel != null)
            ? LabelStyle.From(basicMenuComponent.m_TitleLabel)
            : null;

        ScrollbarStyle scrollbar = ReadScrollbar(basicMenuComponent);
        MenuRepeatTiming menuRepeat = ReadMenuRepeat();
        SliderRepeatTiming sliderRepeat = ReadSliderRepeat(options);

        Il2Cpp.ConsoleComboBox? sampleCombo = FindSampleComboBox(options);
        Il2Cpp.ConsoleSlider? sampleSlider = FindSampleSlider(options);

        BreadcrumbsStyle breadcrumbs = ReadBreadcrumbs(options, sampleCombo);
        ComboBoxStyle comboBox = ReadComboBox(sampleCombo);
        OptionListStyle optionList = ReadOptionList(options, sampleCombo, comboBox, titleStyle, scrollbar);
        SliderStyle slider = ReadSlider(sampleSlider, optionList.Row.ControlOffset);

        return new Theme(
            UILayer: options.gameObject.layer,
            BasicMenu: basicMenu,
            Background: background,
            Breadcrumbs: breadcrumbs,
            OptionList: optionList,
            ComboBox: comboBox,
            Slider: slider,
            MenuRepeat: menuRepeat,
            SliderRepeat: sliderRepeat
        );
    }

    private static Il2Cpp.ConsoleComboBox? FindSampleComboBox(Il2Cpp.Panel_OptionsMenu options)
    {
        if (options.m_GraphicsResolutionPopupList != null)
        {
            return options.m_GraphicsResolutionPopupList;
        }
        if (options.m_ShadowsPopupList != null)
        {
            return options.m_ShadowsPopupList;
        }
        if (options.m_UnitsPopupList != null)
        {
            return options.m_UnitsPopupList;
        }

        return options.GetComponentInChildren<Il2Cpp.ConsoleComboBox>(true);
    }

    private static Il2Cpp.ConsoleSlider? FindSampleSlider(Il2Cpp.Panel_OptionsMenu options)
    {
        if (options.m_FieldOfViewSlider != null)
        {
            return options.m_FieldOfViewSlider;
        }
        if (options.m_MasterSlider != null)
        {
            return options.m_MasterSlider;
        }
        if (options.m_MouseSensitivitySlider != null)
        {
            return options.m_MouseSensitivitySlider;
        }

        return options.GetComponentInChildren<Il2Cpp.ConsoleSlider>(true);
    }

    private static GameObject? FindLeafTab(Il2Cpp.Panel_OptionsMenu options)
    {
        if (options.m_DisplayTab != null)
        {
            return options.m_DisplayTab;
        }
        if (options.m_QualityTab != null)
        {
            return options.m_QualityTab;
        }
        if (options.m_AudioTab != null)
        {
            return options.m_AudioTab;
        }
        if (options.m_ControlsTab != null)
        {
            return options.m_ControlsTab;
        }

        return options.m_AccessibilityTab;
    }

    private static MenuRepeatTiming ReadMenuRepeat()
    {
        MenuRepeatTiming defaults = MenuRepeatTiming.Default;

        return new MenuRepeatTiming(
            FirstDelay: Il2Cpp.Utils.MENU_MOVEMENT_FIRSTDELAY > 0f
                ? Il2Cpp.Utils.MENU_MOVEMENT_FIRSTDELAY
                : defaults.FirstDelay,
            Delay: Il2Cpp.Utils.MENU_MOVEMENT_DELAY > 0f
                ? Il2Cpp.Utils.MENU_MOVEMENT_DELAY
                : defaults.Delay,
            AfterFive: Il2Cpp.Utils.MENU_MOVEMENT_AFTER_FIVE > 0f
                ? Il2Cpp.Utils.MENU_MOVEMENT_AFTER_FIVE
                : defaults.AfterFive,
            AfterFifteen: Il2Cpp.Utils.MENU_MOVEMENT_AFTER_FIFTEEN > 0f
                ? Il2Cpp.Utils.MENU_MOVEMENT_AFTER_FIFTEEN
                : defaults.AfterFifteen,
            Deadzone: Il2Cpp.Utils.m_MenuAxisDeadzone > 0f
                ? Il2Cpp.Utils.m_MenuAxisDeadzone
                : defaults.Deadzone
        );
    }

    private static SliderRepeatTiming ReadSliderRepeat(Il2Cpp.Panel_OptionsMenu source)
    {
        SliderRepeatTiming defaults = SliderRepeatTiming.Default;

        return new SliderRepeatTiming(
            InitialInterval: source.m_SliderTimerMin > 0f
                ? source.m_SliderTimerMin
                : defaults.InitialInterval,
            MinInterval: source.m_SliderTimerMax > 0f
                ? source.m_SliderTimerMax
                : defaults.MinInterval,
            TimeToMaxSpeed: source.m_SliderTimeToMaxScroll > 0f
                ? source.m_SliderTimeToMaxScroll
                : defaults.TimeToMaxSpeed
        );
    }

    private static BackgroundStyle ReadBackground(GameObject? commonBackground)
    {
        if (commonBackground == null)
        {
            Logger.Warning("CommonBackgroundObject is null.");
            return BackgroundStyle.Default;
        }

        var sprites = commonBackground.GetComponentsInChildren<Il2Cpp.UISprite>(true);
        if (sprites.Length == 0)
        {
            Logger.Warning("No UISprite components found in CommonBackgroundObject.");
            return BackgroundStyle.Default;
        }

        List<BackgroundLayer> layers = new(sprites.Length);
        for (int i = 0; i < sprites.Length; i++)
        {
            Il2Cpp.UISprite sprite = sprites[i];
            RectAnchorStyle? rectAnchors = RectAnchorStyle.TryFrom(sprite);

            LayerPlacement placement = rectAnchors is not null
                ? new LayerPlacement.Anchored(rectAnchors)
                : LayerPlacement.Fullscreen();

            layers.Add(new BackgroundLayer(
                Sprite: SpriteStyle.From(sprite),
                LocalScale: sprite.transform.localScale,
                Placement: placement
            ));
        }

        return new BackgroundStyle(layers);
    }

    private static BreadcrumbsStyle ReadBreadcrumbs(
        Il2Cpp.Panel_OptionsMenu options,
        Il2Cpp.ConsoleComboBox? sampleCombo
    )
    {
        GameObject? sourceTab = options.m_VisualsTab != null
            ? options.m_VisualsTab
            : options.m_DisplayTab;

        if (sourceTab == null)
        {
            Logger.Warning("No tab with breadcrumbs found on Panel_OptionsMenu.");
            return BreadcrumbsStyle.Default;
        }

        Transform? menuTransform = options.m_VisualsMenu != null
            ? options.m_VisualsMenu.transform
            : null;

        Transform? controlsTransform = sampleCombo != null
            ? sampleCombo.transform.parent
            : null;

        Il2Cpp.UILabel? foundLabel = null;
        Il2Cpp.UISprite? foundArrow = null;

        var labels = sourceTab.GetComponentsInChildren<Il2Cpp.UILabel>(true);
        for (int i = 0; i < labels.Length; i++)
        {
            Il2Cpp.UILabel candidate = labels[i];
            Transform t = candidate.transform;

            if (!candidate.isAnchored
                || (menuTransform != null && t.IsChildOf(menuTransform))
                || (controlsTransform != null && t.IsChildOf(controlsTransform)))
            {
                continue;
            }

            foundLabel = candidate;
            break;
        }

        var sprites = sourceTab.GetComponentsInChildren<Il2Cpp.UISprite>(true);
        for (int i = 0; i < sprites.Length; i++)
        {
            Il2Cpp.UISprite candidate = sprites[i];
            Transform t = candidate.transform;

            if (!candidate.isAnchored
                || t.parent == sourceTab.transform
                || (menuTransform != null && t.IsChildOf(menuTransform))
                || (controlsTransform != null && t.IsChildOf(controlsTransform)))
            {
                continue;
            }

            foundArrow = candidate;
            break;
        }

        if (foundLabel == null)
        {
            Logger.Warning("Breadcrumb UILabel was not found.");
        }

        if (foundArrow == null)
        {
            Logger.Warning("Breadcrumb arrow UISprite was not found.");
        }

        BreadcrumbsStyle defaults = BreadcrumbsStyle.Default;

        BreadcrumbsArrowOffsets arrowOffsets = foundArrow != null
            ? new BreadcrumbsArrowOffsets(
                Left: foundArrow.leftAnchor.absolute,
                Right: foundArrow.rightAnchor.absolute,
                Bottom: foundArrow.bottomAnchor.absolute,
                Top: foundArrow.topAnchor.absolute
            )
            : defaults.ArrowOffsets;

        int labelLeft = foundLabel != null
            ? foundLabel.leftAnchor.absolute
            : defaults.LabelLeftOffset;

        return new BreadcrumbsStyle(
            Label: foundLabel != null ? LabelStyle.From(foundLabel) : null,
            Arrow: foundArrow != null ? SpriteStyle.From(foundArrow) : null,
            ArrowOffsets: arrowOffsets,
            LabelLeftOffset: labelLeft
        );
    }

    private static ScrollbarStyle ReadScrollbar(Il2Cpp.BasicMenu? basicMenu)
    {
        if (basicMenu == null || basicMenu.m_Scrollbar == null)
        {
            Logger.Warning("BasicMenu or BasicMenu.m_Scrollbar is null. Using default ScrollbarStyle.");
            return ScrollbarStyle.Default;
        }

        var spawner = basicMenu.m_Scrollbar.GetComponentInChildren<Il2Cpp.GenericScrollbarSpawner>(true);
        if (spawner == null || spawner.m_Prefab == null)
        {
            Logger.Warning("GenericScrollbarSpawner or its m_Prefab is missing on BasicMenu.m_Scrollbar.");
            return ScrollbarStyle.Default;
        }

        return new ScrollbarStyle(
            Prefab: spawner.m_Prefab,
            MarginLeftFromDescription: ScrollbarStyle.Default.MarginLeftFromDescription
        );
    }

    private static TweenAlphaStyle ReadTweenAlpha(Il2Cpp.TweenAlpha source) => new(
        From: source.from,
        To: source.to,
        Duration: source.duration,
        IgnoreTimeScale: source.ignoreTimeScale
    );

    private static OptionListStyle ReadOptionList(
        Il2Cpp.Panel_OptionsMenu options,
        Il2Cpp.ConsoleComboBox? sampleCombo,
        ComboBoxStyle comboBox,
        LabelStyle? titleStyle,
        ScrollbarStyle scrollbar
    )
    {
        OptionListStyle defaults = OptionListStyle.Default;

        float rowSpacing = options.m_MenuItemSpacing != 0f
            ? Mathf.Abs(options.m_MenuItemSpacing)
            : defaults.RowSpacing;

        OptionRowStyle row = ReadOptionRow(sampleCombo, comboBox, rowSpacing);
        OptionDescriptionStyle description = ReadOptionDescription(options);
        BackgroundStyle pageBackground = ReadLeafBackground(options, FindLeafTab(options));

        int sectionWidth = Mathf.Max(200, (int)(description.OffsetX - SectionHeaderRightMargin));
        LabelStyle? sectionHeader = (row.Name is not null && titleStyle is not null)
            ? row.Name with
            {
                Widget = row.Name.Widget with
                {
                    Color = titleStyle.Widget.Color,
                    Width = sectionWidth
                },
                OverflowMethod = Il2Cpp.UILabel.Overflow.ShrinkContent
            }
            : row.Name;

        AnchorStyle anchor = defaults.Anchor;
        Vector3 firstRowOffset = defaults.FirstRowOffset;

        if (sampleCombo != null)
        {
            Transform? container = sampleCombo.transform.parent;
            Il2Cpp.UIAnchor? uiAnchor = container != null
                ? container.GetComponent<Il2Cpp.UIAnchor>()
                : null;

            if (uiAnchor != null)
            {
                anchor = AnchorStyle.From(uiAnchor);
            }
            else
            {
                Logger.Warning("UIAnchor not found on sample option container. Using default anchor.");
            }

            Vector3 labelLocalOffset = sampleCombo.m_LableName != null
                ? sampleCombo.m_LableName.transform.localPosition
                : Vector3.zero;

            firstRowOffset = sampleCombo.transform.localPosition + labelLocalOffset;
        }

        return new OptionListStyle(
            Anchor: anchor,
            FirstRowOffset: firstRowOffset,
            Row: row,
            Description: description,
            Scrollbar: scrollbar,
            Background: pageBackground,
            SectionHeader: sectionHeader,
            RowSpacing: rowSpacing,
            ViewportHeight: defaults.ViewportHeight,
            ClipSoftnessY: defaults.ClipSoftnessY
        );
    }

    private static BackgroundStyle ReadLeafBackground(Il2Cpp.Panel_OptionsMenu options, GameObject? leafTab)
    {
        if (leafTab == null)
        {
            Logger.Warning("Leaf settings tab is null.");
            return BackgroundStyle.Default;
        }

        Transform referenceSpace = (options.m_MainTab != null && options.m_MainTab.transform.parent != null)
            ? options.m_MainTab.transform.parent
            : options.transform;

        Transform tabTransform = leafTab.transform;
        List<BackgroundLayer> layers = new(3);

        for (int i = 0; i < tabTransform.childCount; i++)
        {
            Il2Cpp.UISprite? sprite = tabTransform.GetChild(i).GetComponent<Il2Cpp.UISprite>();
            if (sprite == null)
            {
                continue;
            }

            string name = sprite.gameObject.name.ToLowerInvariant();
            bool isBackgroundLayer = name.Contains("mark")
                                  || name.Contains("vignette")
                                  || name.Contains("bg")
                                  || name.Contains("background");

            if (!isBackgroundLayer)
            {
                continue;
            }

            RectAnchorStyle? rectAnchors = RectAnchorStyle.TryFrom(sprite);
            LayerPlacement placement;

            if (rectAnchors is not null)
            {
                placement = new LayerPlacement.Anchored(rectAnchors);
            }
            else if (name.Contains("vignette") || name.Contains("bg") || name.Contains("background"))
            {
                placement = LayerPlacement.Fullscreen();
            }
            else
            {
                Vector3 localPos = referenceSpace.InverseTransformPoint(sprite.transform.position);
                placement = new LayerPlacement.Direct(localPos);
            }

            layers.Add(new BackgroundLayer(
                Sprite: SpriteStyle.From(sprite),
                LocalScale: sprite.transform.localScale,
                Placement: placement
            ));
        }

        if (layers.Count == 0)
        {
            Logger.Warning("No background layers (bg, vignette, mark) found on leaf tab.");
            return BackgroundStyle.Default;
        }

        return new BackgroundStyle(layers);
    }

    private static OptionRowStyle ReadOptionRow(
        Il2Cpp.ConsoleComboBox? sample,
        ComboBoxStyle comboBox,
        float rowSpacing
    )
    {
        OptionRowStyle defaults = OptionRowStyle.Default;

        if (sample == null)
        {
            Logger.Warning("Sample ConsoleComboBox is null. Using default OptionRowStyle.");
            return defaults;
        }

        Il2Cpp.UILabel? nameLabel = sample.m_LableName;
        Il2Cpp.UILabel? valueLabel = sample.m_LableValue;

        LabelStyle? name = nameLabel != null
            ? LabelStyle.From(nameLabel)
            : null;

        if (name is null)
        {
            Logger.Warning("ConsoleComboBox.m_LableName is null.");
        }

        Il2Cpp.UISprite? bgSprite = sample.m_Background != null
            ? sample.m_Background.GetComponent<Il2Cpp.UISprite>()
            : null;

        SpriteStyle? highlight = bgSprite != null
            ? SpriteStyle.From(bgSprite)
            : null;

        if (highlight is null)
        {
            Logger.Warning("ConsoleComboBox.m_Background UISprite is null.");
        }

        Vector3 highlightOffset = (sample.m_Background != null && nameLabel != null)
            ? sample.m_Background.transform.localPosition - nameLabel.transform.localPosition
            : defaults.HighlightOffset;

        Vector2 controlOffset = (nameLabel != null && valueLabel != null)
            ? (Vector2)(valueLabel.transform.localPosition - nameLabel.transform.localPosition)
            : defaults.ControlOffset;

        int leftArrowWidth = comboBox.LeftArrow.Sprite?.Widget.Width ?? DefaultArrowWidth;
        int rightArrowWidth = comboBox.RightArrow.Sprite?.Widget.Width ?? DefaultArrowWidth;

        if (name is not null)
        {
            float leftArrowEdgeX = controlOffset.x + comboBox.LeftArrow.Offset.x - leftArrowWidth * 0.5f;
            int safeWidth = Mathf.Max(100, (int)(leftArrowEdgeX - 8f));
            int safeHeight = Mathf.Max(name.Widget.Height, name.FontSize.Max + 4);

            name = name with
            {
                Widget = name.Widget with
                {
                    Width = safeWidth,
                    Height = safeHeight
                },
                OverflowMethod = Il2Cpp.UILabel.Overflow.ShrinkContent
            };
        }

        int calculatedRowWidth = Mathf.RoundToInt(
            controlOffset.x + comboBox.RightArrow.Offset.x + rightArrowWidth * 0.5f + 8f
        );

        BoxCollider? rowCollider = sample.GetComponent<BoxCollider>();
        int hitAreaWidth = (rowCollider != null && rowCollider.size.x > 0f)
            ? Mathf.Max(Mathf.RoundToInt(rowCollider.size.x), calculatedRowWidth)
            : calculatedRowWidth;

        int hitAreaHeight = (rowCollider != null && rowCollider.size.y > 0f)
            ? Mathf.RoundToInt(rowCollider.size.y)
            : Mathf.RoundToInt(rowSpacing);

        Il2Cpp.TweenAlpha? highlightTween = sample.m_Background != null
            ? sample.m_Background.GetComponent<Il2Cpp.TweenAlpha>()
            : null;

        TweenAlphaStyle highlightFade = highlightTween != null
            ? ReadTweenAlpha(highlightTween)
            : defaults.HighlightFade;

        return new OptionRowStyle(
            Name: name,
            Highlight: highlight,
            HighlightOffset: highlightOffset,
            ControlOffset: controlOffset,
            HitAreaSize: new Vector2Int(hitAreaWidth, hitAreaHeight),
            HighlightFade: highlightFade
        );
    }

    private static OptionDescriptionStyle ReadOptionDescription(Il2Cpp.Panel_OptionsMenu options)
    {
        OptionDescriptionStyle defaults = OptionDescriptionStyle.Default;

        LabelStyle? label = options.m_OptionDescriptionLabel != null
            ? LabelStyle.From(options.m_OptionDescriptionLabel)
            : null;

        if (label is null)
        {
            Logger.Warning("Panel_OptionsMenu.m_OptionDescriptionLabel is null.");
        }

        float offsetX = options.m_DescriptionLabelHorizontalPosition != 0f
            ? options.m_DescriptionLabelHorizontalPosition
            : defaults.OffsetX;

        return new OptionDescriptionStyle(label, offsetX);
    }

    private static ComboBoxStyle ReadComboBox(Il2Cpp.ConsoleComboBox? comboBox)
    {
        ComboBoxStyle defaults = ComboBoxStyle.Default;

        if (comboBox == null)
        {
            return defaults;
        }

        LabelStyle? value = comboBox.m_LableValue != null
            ? LabelStyle.From(comboBox.m_LableValue)
            : null;

        if (value is null)
        {
            Logger.Warning("ConsoleComboBox.m_LableValue is null.");
        }

        Il2Cpp.UISprite? leftSprite = comboBox.m_ButtonDecrease != null
            ? comboBox.m_ButtonDecrease.GetComponentInChildren<Il2Cpp.UISprite>(true)
            : null;

        Il2Cpp.UISprite? rightSprite = comboBox.m_ButtonIncrease != null
            ? comboBox.m_ButtonIncrease.GetComponentInChildren<Il2Cpp.UISprite>(true)
            : null;

        SpriteStyle? arrowLeft = leftSprite != null
            ? SpriteStyle.From(leftSprite)
            : null;

        SpriteStyle? arrowRight = rightSprite != null
            ? SpriteStyle.From(rightSprite)
            : null;

        if (arrowLeft is null)
        {
            Logger.Warning("ConsoleComboBox.m_ButtonDecrease UISprite is null.");
        }

        if (arrowRight is null)
        {
            Logger.Warning("ConsoleComboBox.m_ButtonIncrease UISprite is null.");
        }

        Il2Cpp.UIButtonColor? buttonColorSource;
        if (comboBox.m_ButtonDecrease != null)
        {
            buttonColorSource = (Il2Cpp.UIButton?)comboBox.m_ButtonDecrease;
        }
        else
        {
            buttonColorSource = comboBox.m_ButtonIncrease;
        }

        ButtonColorStyle arrowButtonColors = buttonColorSource != null
            ? ButtonColorStyle.From(buttonColorSource)
            : defaults.ArrowButtonColors;

        BoxCollider? arrowCollider = null;
        if (comboBox.m_ButtonDecrease != null)
        {
            arrowCollider = comboBox.m_ButtonDecrease.GetComponent<BoxCollider>();
        }
        if (arrowCollider == null && comboBox.m_ButtonIncrease != null)
        {
            arrowCollider = comboBox.m_ButtonIncrease.GetComponent<BoxCollider>();
        }

        Vector2 arrowColliderSize = (arrowCollider != null && arrowCollider.size.x > 0f)
            ? new Vector2(arrowCollider.size.x, arrowCollider.size.y)
            : defaults.ArrowColliderSize;

        Vector3 valuePos = comboBox.m_LableValue != null
            ? comboBox.m_LableValue.transform.localPosition
            : Vector3.zero;

        Transform? leftButtonTransform = comboBox.m_ButtonDecrease != null
            ? comboBox.m_ButtonDecrease.transform
            : null;

        Transform? rightButtonTransform = comboBox.m_ButtonIncrease != null
            ? comboBox.m_ButtonIncrease.transform
            : null;

        Vector2 arrowLeftOffset = ReadArrowOffset(
            comboBox.transform,
            leftButtonTransform,
            leftSprite,
            valuePos,
            defaults.LeftArrow.Offset
        );

        Vector2 arrowRightOffset = ReadArrowOffset(
            comboBox.transform,
            rightButtonTransform,
            rightSprite,
            valuePos,
            defaults.RightArrow.Offset
        );

        if (value is not null)
        {
            int arrowWidth = arrowLeft?.Widget.Width
                          ?? arrowRight?.Widget.Width
                          ?? DefaultArrowWidth;
            float arrowSpan = Mathf.Abs(arrowRightOffset.x - arrowLeftOffset.x);
            int safeWidth = Mathf.Max(60, (int)(arrowSpan - arrowWidth * 1.5f));
            int safeHeight = Mathf.Max(value.Widget.Height, value.FontSize.Max + 4);

            value = value with
            {
                Widget = value.Widget with
                {
                    Width = safeWidth,
                    Height = safeHeight
                },
                OverflowMethod = Il2Cpp.UILabel.Overflow.ShrinkContent
            };
        }

        return new ComboBoxStyle(
            Value: value,
            LeftArrow: new ComboBoxArrowStyle(arrowLeft, arrowLeftOffset),
            RightArrow: new ComboBoxArrowStyle(arrowRight, arrowRightOffset),
            ArrowButtonColors: arrowButtonColors,
            ArrowColliderSize: arrowColliderSize
        );
    }

    private static Vector2 ReadArrowOffset(
        Transform comboTransform,
        Transform? buttonTransform,
        Il2Cpp.UISprite? sprite,
        Vector3 valuePos,
        Vector2 fallback
    )
    {
        if (sprite != null)
        {
            Vector3 localPos = comboTransform.InverseTransformPoint(sprite.transform.position);
            return (Vector2)(localPos - valuePos);
        }

        if (buttonTransform != null)
        {
            return (Vector2)(buttonTransform.localPosition - valuePos);
        }

        return fallback;
    }

    private static SliderStyle ReadSlider(Il2Cpp.ConsoleSlider? slider, Vector2 rowControlOffset)
    {
        SliderStyle defaults = SliderStyle.Default;

        if (slider == null)
        {
            Logger.Warning("Sample ConsoleSlider is null. Using default SliderStyle.");
            return defaults;
        }

        GameObject? holder = slider.m_SliderObject;

        Il2Cpp.GenericSliderSpawner? spawner = holder != null
            ? holder.GetComponent<Il2Cpp.GenericSliderSpawner>()
            : null;

        GameObject? prefab = spawner != null
            ? spawner.m_Prefab
            : null;

        if (prefab == null)
        {
            Logger.Warning("GenericSliderSpawner.m_Prefab is missing on ConsoleSlider.");
        }

        Vector2 slotOffset = defaults.SlotOffset;
        if (holder != null && slider.m_LableName != null)
        {
            Vector3 diff = holder.transform.localPosition - slider.m_LableName.transform.localPosition;
            slotOffset = new Vector2(diff.x - rowControlOffset.x, diff.y - rowControlOffset.y);
        }

        return new SliderStyle(
            Prefab: prefab,
            SlotOffset: slotOffset,
            DefaultSteps: defaults.DefaultSteps
        );
    }
}
