using ModSettings.Specs;
using ModSettings.Ui;

namespace ModSettings.Options;

internal sealed class NavigationManager
{
    private readonly Il2Cpp.Panel_OptionsMenu _options;
    private readonly Theme _theme;
    private readonly Stack<PageView> _stack = new();

    public bool HasActivePage => _stack.Count > 0;

    public NavigationManager(Il2Cpp.Panel_OptionsMenu options, Theme theme)
    {
        if (options == null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        ArgumentNullException.ThrowIfNull(theme);

        _options = options;
        _theme = theme;
    }

    public void OpenModsRoot()
    {
        Clear();
        NavigationPageSpec rootSpec = MenuRegistry.BuildRootSpec();
        Push(rootSpec);
    }

    public void Push(PageSpec pageSpec)
    {
        ArgumentNullException.ThrowIfNull(pageSpec);

        if (_options == null)
        {
            return;
        }

        List<string> breadcrumbs = BuildBreadcrumbTitles(pageSpec.Title);
        PageView? view = TryCreateView(pageSpec, breadcrumbs);
        if (view is null)
        {
            return;
        }

        if (_stack.Count > 0)
        {
            _stack.Peek().OnHide();
        }

        _stack.Push(view);
        _options.SetTabActive(view.TabObject);
        view.OnShow();
    }

    public bool TryPop()
    {
        if (_stack.Count == 0)
        {
            return false;
        }

        Il2Cpp.GameAudioManager.PlayGUIButtonBack();

        PageView current = _stack.Pop();
        current.Dispose();

        if (_options == null)
        {
            return true;
        }

        if (_stack.Count > 0)
        {
            PageView parent = _stack.Peek();
            _options.SetTabActive(parent.TabObject);
            parent.OnShow();
        }
        else if (_options.m_MainTab != null)
        {
            _options.SetTabActive(_options.m_MainTab);
        }

        return true;
    }

    public void Clear()
    {
        while (_stack.Count > 0)
        {
            _stack.Pop().Dispose();
        }
    }

    public void OnUpdate()
    {
        if (_stack.Count == 0 || _options == null || !_options.IsEnabled())
        {
            return;
        }

        if (Il2Cpp.InputManager.GetEscapePressed(_options))
        {
            _options.OnCancel();
            return;
        }

        _stack.Peek().OnUpdate();
    }

    public bool TryConfirm()
    {
        if (_stack.Count == 0)
        {
            return false;
        }

        return _stack.Peek().OnConfirm();
    }

    private PageView? TryCreateView(PageSpec spec, IReadOnlyList<string> breadcrumbs) =>
        spec switch
        {
            NavigationPageSpec navSpec => NavigationPageView.TryCreate(
                navSpec,
                _options,
                _theme,
                breadcrumbs,
                Push
            ),
            SettingsPageSpec settingsSpec => SettingsPageView.TryCreate(
                settingsSpec,
                _options,
                _theme,
                breadcrumbs
            ),
            _ => throw new NotSupportedException($"Unsupported PageSpec type: {spec.GetType().Name}")
        };

    private List<string> BuildBreadcrumbTitles(string nextTitle)
    {
        List<string> list = [with(_stack.Count + 1)];

        foreach (PageView page in _stack)
        {
            list.Add(page.Spec.Title);
        }

        list.Reverse();
        list.Add(nextTitle);

        return list;
    }
}
