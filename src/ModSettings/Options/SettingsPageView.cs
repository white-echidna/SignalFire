using UnityEngine;

using ModSettings.Specs;

using ModSettings.Ui;
using ModSettings.Ui.Elements;
using ModSettings.Ui.Models;
using ModSettings.Ui.Styles;

namespace ModSettings.Options;

internal sealed class SettingsPageView : PageView
{
    private readonly SettingsPageSpec _spec;
    private readonly OptionList _list;
    private readonly SettingsSession _session = new();
    private readonly float _deadzone;

    private SettingsPageView(
        SettingsPageSpec spec,
        GameObject tabObject,
        Il2Cpp.Panel_OptionsMenu options,
        Theme theme,
        IReadOnlyList<string> breadcrumbPath
    ) : base(spec, tabObject, options, ResolveBackgroundStyle(theme), theme, breadcrumbPath)
    {
        _spec = spec;
        _deadzone = theme.MenuRepeat.Deadzone;

        int parentPanelDepth = 0;
        if (options.m_Panel != null)
        {
            parentPanelDepth = options.m_Panel.depth;
        }

        _list = new OptionList(
            TabObject,
            parentPanelDepth,
            theme.OptionList,
            theme.MenuRepeat,
            theme.UILayer
        );

        _session.OnDirtyChanged += UpdateConfirmationState;

        BuildItems(spec.Items, theme);
        _list.FinalizeLayout();
    }

    public static SettingsPageView? TryCreate(
        SettingsPageSpec spec,
        Il2Cpp.Panel_OptionsMenu options,
        Theme theme,
        IReadOnlyList<string> breadcrumbPath
    )
    {
        ArgumentNullException.ThrowIfNull(spec);
        ArgumentNullException.ThrowIfNull(theme);
        ArgumentNullException.ThrowIfNull(breadcrumbPath);

        if (options == null)
        {
            return null;
        }

        GameObject? tab = CreateTabObject(spec.Id, options, theme.UILayer);
        if (tab == null)
        {
            return null;
        }

        return new SettingsPageView(spec, tab, options, theme, breadcrumbPath);
    }

    public override void OnShow()
    {
        if (IsDisposed)
        {
            return;
        }

        base.OnShow();
        _session.Refresh();
        _list.ResetInput();
        UpdateConfirmationState(_session.IsDirty);
    }

    public override void OnHide()
    {
        if (IsDisposed)
        {
            return;
        }

        _list.ResetInput();
        _session.Revert();
        UpdateConfirmationState(false);
    }

    public override void OnUpdate()
    {
        if (IsDisposed)
        {
            return;
        }

        NavigationInput input = NavigationInputReader.Read(Options, _deadzone);
        _list.Update(input);
    }

    public override bool OnConfirm()
    {
        if (IsDisposed)
        {
            return false;
        }

        if (_session.Commit())
        {
            _spec.OnConfirm?.Invoke();
            Il2Cpp.GameAudioManager.PlayGuiConfirm();
        }

        UpdateConfirmationState(_session.IsDirty);
        return true;
    }

    protected override void OnDispose()
    {
        _session.OnDirtyChanged -= UpdateConfirmationState;
        _session.Revert();
        _session.Clear();
        UpdateConfirmationState(false);

        _list.Dispose();
    }

    private void BuildItems(IReadOnlyList<SettingItemSpec> items, Theme theme)
    {
        for (int i = 0; i < items.Count; i++)
        {
            switch (items[i])
            {
                case SectionHeaderSpec section:
                    _list.AddSectionHeader(section.Title);
                    break;

                case ChoiceSettingSpec choice:
                    BuildChoiceRow(choice, theme);
                    break;

                case SliderSettingSpec slider:
                    BuildSliderRow(slider, theme);
                    break;
            }
        }
    }

    private void BuildChoiceRow(ChoiceSettingSpec spec, Theme theme)
    {
        OptionRow<ComboBox>? row = _list.AddRow(
            $"Row_{spec.Id}",
            spec.Title,
            spec.Description,
            slot => ComboBox.TryCreate(
                slot,
                spec.Choices,
                theme.ComboBox,
                theme.MenuRepeat,
                spec.Get(),
                theme.UILayer
            )
        );

        if (row is not null)
        {
            _session.Bind(row.Control, spec);
        }
    }

    private void BuildSliderRow(SliderSettingSpec spec, Theme theme)
    {
        SliderOptions options = new(
            min: spec.Min,
            max: spec.Max,
            initialValue: spec.Get(),
            steps: spec.Steps,
            format: spec.Format,
            formatter: spec.Formatter
        );

        OptionRow<Slider>? row = _list.AddRow(
            $"Row_{spec.Id}",
            spec.Title,
            spec.Description,
            slot => Slider.TryCreate(
                slot,
                options,
                theme.Slider,
                theme.SliderRepeat,
                theme.UILayer
            )
        );

        if (row is not null)
        {
            _session.Bind(row.Control, spec, Mathf.Approximately);
        }
    }

    private void UpdateConfirmationState(bool needsConfirmation)
    {
        if (Options != null)
        {
            Options.m_SettingsNeedConfirmation = needsConfirmation;
        }
    }

    private static BackgroundStyle ResolveBackgroundStyle(Theme theme) =>
        theme.OptionList.Background.Layers.Count > 0
            ? theme.OptionList.Background
            : theme.Background;
}
