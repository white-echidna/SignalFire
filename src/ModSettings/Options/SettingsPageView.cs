using ModSettings.Specs;

using ModSettings.Ui;
using ModSettings.Ui.Styles;
using ModSettings.Ui.Elements;

#pragma warning disable IDE0031

namespace ModSettings.Options;

internal sealed class SettingsPageView : PageView
{
    private readonly SettingsPageSpec _spec;
    private readonly Il2Cpp.Panel_OptionsMenu _options;
    private readonly Background? _background;
    private readonly Breadcrumbs? _breadcrumbs;
    private readonly OptionList? _list;

    private readonly Dictionary<string, Action> _pendingCommits = [];
    private readonly Dictionary<string, Action> _pendingReverts = [];
    private bool _isDirty;

    public SettingsPageView(
        SettingsPageSpec spec,
        Il2Cpp.Panel_OptionsMenu options,
        Theme theme,
        IReadOnlyList<string> breadcrumbPath
    ) : base(spec, CreateTabObject(spec.Id, options, theme.UILayer))
    {
        _spec = spec;
        _options = options;

        if (TabObject == null)
        {
            return;
        }

        Il2Cpp.UILabel? headerLabel = GetOptionsHeaderLabel(options);
        int parentPanelDepth = options.m_Panel != null ? options.m_Panel.depth : 0;

        BackgroundStyle bgStyle = theme.OptionList.Background.Layers.Count > 0
            ? theme.OptionList.Background
            : theme.Background;

        _background = new Background(TabObject, options.gameObject, bgStyle, theme.UILayer);
        _breadcrumbs = new Breadcrumbs(TabObject, headerLabel, theme.Breadcrumbs, theme.UILayer, breadcrumbPath);

        _list = new OptionList(
            TabObject,
            parentPanelDepth,
            theme.OptionList,
            theme.MenuRepeat,
            theme.UILayer
        );

        BuildItems(spec.Items ?? [], theme);
        _list.FinalizeLayout();
    }

    public override void OnShow()
    {
        _background?.Refresh();
        _breadcrumbs?.RefreshAnchors();
        UpdateConfirmationState();
    }

    public override void OnHide()
    {
        if (_pendingReverts.Count > 0)
        {
            foreach (Action revert in _pendingReverts.Values)
            {
                revert();
            }
            _pendingReverts.Clear();
        }

        _pendingCommits.Clear();
        _isDirty = false;

        if (_options != null)
        {
            _options.m_SettingsNeedConfirmation = false;
        }
    }

    public override void OnUpdate()
    {
        _list?.Update(_options);
    }

    public override bool OnConfirm()
    {
        if (_isDirty)
        {
            var commits = new List<Action>(_pendingCommits.Values);
            _pendingCommits.Clear();
            _pendingReverts.Clear();
            _isDirty = false;

            for (int i = 0; i < commits.Count; i++)
            {
                commits[i]();
            }

            _spec.OnConfirm?.Invoke();
            Il2Cpp.GameAudioManager.PlayGuiConfirm();
        }

        UpdateConfirmationState();
        return true;
    }

    private void BuildItems(IReadOnlyList<SettingItemSpec> items, Theme theme)
    {
        for (int i = 0; i < items.Count; i++)
        {
            switch (items[i])
            {
                case SectionHeaderSpec section:
                    _list?.AddSectionHeader(section.Title);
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
        if (_list == null) return;

        int committedIndex = spec.Get();

        OptionRow<ComboBox> row = OptionRow.From(
            _list.ContentRoot,
            spec.Id,
            spec.Title,
            spec.Description,
            theme.OptionList.Row,
            theme.ComboBox,
            theme.MenuRepeat,
            theme.UILayer
        );

        row.Control.SetItems(spec.Choices, committedIndex);
        committedIndex = row.Control.SelectedIndex;

        row.Control.OnChanged += newIndex =>
        {
            spec.OnPreview?.Invoke(newIndex);

            if (newIndex == committedIndex)
            {
                _pendingCommits.Remove(spec.Id);
                _pendingReverts.Remove(spec.Id);
            }
            else
            {
                _isDirty = true;
                _pendingCommits[spec.Id] = () =>
                {
                    spec.Set(newIndex);
                    committedIndex = newIndex;
                };
                _pendingReverts[spec.Id] = () => spec.OnPreview?.Invoke(committedIndex);
            }

            UpdateConfirmationState();
        };

        _list.AddRow(row);
    }

    private void BuildSliderRow(SliderSettingSpec spec, Theme theme)
    {
        if (_list == null) return;

        float committedValue = spec.Get();

        OptionRow<Slider> row = OptionRow.From(
            _list.ContentRoot,
            spec.Id,
            spec.Title,
            spec.Description,
            theme.OptionList.Row,
            theme.Slider,
            theme.SliderRepeat,
            theme.UILayer
        );

        row.Control.Configure(spec.Min, spec.Max, committedValue, spec.Steps, spec.Format);
        committedValue = row.Control.Value;

        row.Control.OnChanged += newValue =>
        {
            spec.OnPreview?.Invoke(newValue);

            if (UnityEngine.Mathf.Approximately(newValue, committedValue))
            {
                _pendingCommits.Remove(spec.Id);
                _pendingReverts.Remove(spec.Id);
            }
            else
            {
                _isDirty = true;
                _pendingCommits[spec.Id] = () =>
                {
                    spec.Set(newValue);
                    committedValue = newValue;
                };
                _pendingReverts[spec.Id] = () => spec.OnPreview?.Invoke(committedValue);
            }

            UpdateConfirmationState();
        };

        _list.AddRow(row);
    }

    private void UpdateConfirmationState()
    {
        _options.m_SettingsNeedConfirmation = _isDirty;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            OnHide();

            _list?.Dispose();
            _breadcrumbs?.Dispose();
            _background?.Dispose();

            _pendingCommits.Clear();
            _pendingReverts.Clear();
        }

        base.Dispose(disposing);
    }
}
