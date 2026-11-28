using System.Collections.Generic;

using ModSettings.Specs;
using ModSettings.Ui;

namespace ModSettings.Options;

internal sealed class NavigationManager(Il2Cpp.Panel_OptionsMenu options, Theme theme)
{
    private readonly Il2Cpp.Panel_OptionsMenu _options = options;
    private readonly Theme _theme = theme;
    private readonly Stack<PageView> _stack = new();

    public bool HasActivePage => _stack.Count > 0;

    public void OpenModsRoot()
    {
        Clear();
        MenuPageSpec rootSpec = MenuRegistry.BuildRootSpec();
        Push(rootSpec);
    }

    public void Push(PageNode pageSpec)
    {
        if (_stack.Count > 0)
        {
            _stack.Peek().OnHide();
        }

        List<string> breadcrumbs = BuildBreadcrumbTitles(pageSpec.Title);

        PageView view = CreateView(pageSpec, breadcrumbs);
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
        current.Destroy(_options);

        if (_stack.Count > 0)
        {
            PageView parent = _stack.Peek();
            _options.SetTabActive(parent.TabObject);
            parent.OnShow();
        }
        else
        {
            _options.SetTabActive(_options.m_MainTab);
        }

        return true;
    }

    public void Clear()
    {
        while (_stack.Count > 0)
        {
            _stack.Pop().Destroy(_options);
        }
    }

    public void OnUpdate()
    {
        if (_stack.Count == 0 || !_options.IsEnabled())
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

    private PageView CreateView(PageNode spec, IReadOnlyList<string> breadcrumbs)
    {
        if (spec is MenuPageSpec menuSpec)
        {
            return new MenuPageView(menuSpec, _options, _theme, breadcrumbs, Push);
        }

        var placeholderSpec = new MenuPageSpec(
            Id: spec.Id,
            Title: spec.Title,
            Items: new[]
            {
                new MenuItemSpec(
                    Id: "placeholder_item",
                    Title: "СТРАНИЦА НАСТРОЕК (ШАГ 2.2)",
                    Description: spec.Description ?? "Здесь появятся контролы настроек на Шаге 2.2."
                )
            },
            Description: spec.Description
        );
        return new MenuPageView(placeholderSpec, _options, _theme, breadcrumbs, Push);
    }

    private List<string> BuildBreadcrumbTitles(string nextTitle)
    {
        var list = new List<string>(_stack.Count + 1);

        foreach (PageView page in _stack)
        {
            list.Add(page.Spec.Title);
        }

        list.Reverse();
        list.Add(nextTitle);

        return list;
    }
}
