namespace ModSettings.Ui;

internal sealed record Theme(
    int UILayer,
    BasicMenuStyle BasicMenu,
    BackgroundStyle Background,
    BreadcrumbsStyle Breadcrumbs,
    OptionListStyle OptionList,
    ComboBoxStyle ComboBox,
    SliderStyle Slider
)
{
    public static readonly Theme Empty = new(
        UILayer: 5,
        BasicMenu: BasicMenuStyle.Empty,
        Background: BackgroundStyle.Empty,
        Breadcrumbs: BreadcrumbsStyle.Empty,
        OptionList: OptionListStyle.Empty,
        ComboBox: ComboBoxStyle.Empty,
        Slider: SliderStyle.Empty
    );
}
