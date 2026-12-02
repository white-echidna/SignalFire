using ModSettings.Specs;
using ModSettings.Ui;
using ModSettings.Ui.Elements;

namespace ModSettings.Options;

internal sealed class MenuPageView : PageView
{
    private readonly Background? _background;
    private readonly Breadcrumbs? _breadcrumbs;
    private readonly BasicMenu? _menu;

    public MenuPageView(
        MenuPageSpec spec,
        Il2Cpp.Panel_OptionsMenu options,
        Theme theme,
        IReadOnlyList<string> breadcrumbPath,
        Action<PageNode> onNavigate
    ) : base(spec, CreateTabObject(spec.Id, options, theme.UILayer))
    {
        if (TabObject == null)
        {
            return;
        }

        _background = new Background(
            TabObject,
            options.gameObject,
            theme.Background,
            theme.UILayer
        );

        _breadcrumbs = new Breadcrumbs(
            TabObject,
            GetOptionsHeaderLabel(options),
            theme.Breadcrumbs,
            theme.UILayer,
            breadcrumbPath
        );

        _menu = new BasicMenu(
            TabObject,
            options,
            theme.BasicMenu,
            theme.UILayer
        );

        for (int i = 0; i < spec.Items.Count; i++)
        {
            MenuItemSpec item = spec.Items[i];
            MenuItemSpec currentItem = item;

            _menu?.AddItem(
                currentItem.Id,
                currentItem.Title,
                currentItem.Description,
                currentItem.SecondaryText,
                () =>
                {
                    Il2Cpp.GameAudioManager.PlayGUIButtonClick();
                    currentItem.OnClick?.Invoke();

                    if (currentItem.TargetPage != null)
                    {
                        onNavigate(currentItem.TargetPage);
                    }
                }
            );
        }

        _menu?.Refresh();
    }

    public override void OnShow()
    {
        _background?.Refresh();
        _breadcrumbs?.RefreshAnchors();
        _menu?.Show();
    }

    public override void OnHide() => _menu?.Hide();

    public override void OnUpdate()
    {
        _menu?.Update();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _menu?.Dispose();
            _breadcrumbs?.Dispose();
            _background?.Dispose();
        }

        base.Dispose(disposing);
    }
}
