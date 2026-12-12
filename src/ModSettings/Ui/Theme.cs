using ModSettings.Ui.Styles;

namespace ModSettings.Ui;

/// <summary>
/// Represents the complete set of UI styles and global parameters.
/// </summary>
internal sealed record Theme(
    int UILayer,
    BasicMenuStyle BasicMenu,
    BackgroundStyle Background,
    BreadcrumbsStyle Breadcrumbs,
    OptionListStyle OptionList,
    ComboBoxStyle ComboBox,
    SliderStyle Slider,
    MenuRepeatTiming MenuRepeat,
    SliderRepeatTiming SliderRepeat
)
{
    /// <summary>
    /// A fallback theme with default parameters.
    /// </summary>
    public static readonly Theme Default = new(
        UILayer: 5,
        BasicMenu: BasicMenuStyle.Default,
        Background: BackgroundStyle.Default,
        Breadcrumbs: BreadcrumbsStyle.Default,
        OptionList: OptionListStyle.Default,
        ComboBox: ComboBoxStyle.Default,
        Slider: SliderStyle.Default,
        MenuRepeat: MenuRepeatTiming.Default,
        SliderRepeat: SliderRepeatTiming.Default
    );
}
