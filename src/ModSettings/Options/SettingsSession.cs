using ModSettings.Specs;
using ModSettings.Ui.Elements;

namespace ModSettings.Options;

internal sealed class SettingsSession
{
    private interface ISettingBinding
    {
        bool HasPendingChange { get; }
        void Commit();
        void Revert();
        void Refresh();
        void Detach();
    }

    private sealed class SettingBinding<T> : ISettingBinding
    {
        private readonly SettingsSession _session;
        private readonly Control<T> _control;
        private readonly ValueSettingSpec<T> _spec;
        private readonly Func<T, T, bool> _equals;

        private T _committedValue;

        public bool HasPendingChange => !_equals(_control.Value, _committedValue);

        public SettingBinding(
            SettingsSession session,
            Control<T> control,
            ValueSettingSpec<T> spec,
            Func<T, T, bool> equals
        )
        {
            _session = session;
            _control = control;
            _spec = spec;
            _equals = equals;
            _committedValue = control.Value;

            _control.OnChanged += HandleControlChanged;
        }

        public void Commit()
        {
            T current = _control.Value;
            _committedValue = current;
            _spec.Set(current);
        }

        public void Revert()
        {
            if (!HasPendingChange)
            {
                return;
            }

            if (!_control.IsDisposed)
            {
                // Updates both UI and live preview via HandleControlChanged.
                _control.SetValue(_committedValue);
            }
            else
            {
                _spec.OnPreview?.Invoke(_committedValue);
            }
        }

        public void Refresh()
        {
            if (_control.IsDisposed)
            {
                return;
            }

            _control.SetValue(_spec.Get());
            _committedValue = _control.Value;
        }

        public void Detach()
        {
            _control.OnChanged -= HandleControlChanged;
        }

        private void HandleControlChanged(T newValue)
        {
            if (_session._isRefreshing)
            {
                return;
            }

            _spec.OnPreview?.Invoke(newValue);
            _session.MarkDirty();
        }
    }

    private readonly List<ISettingBinding> _bindings = [];

    private bool _isDirty;
    private bool _suppressDirty;
    private bool _isRefreshing;

    public bool IsDirty => _isDirty;

    public event Action<bool>? OnDirtyChanged;

    public void Bind<T>(
        Control<T> control,
        ValueSettingSpec<T> spec,
        Func<T, T, bool>? equals = null
    )
    {
        ArgumentNullException.ThrowIfNull(control);
        ArgumentNullException.ThrowIfNull(spec);

        Func<T, T, bool> comparer = equals ?? EqualityComparer<T>.Default.Equals;
        _bindings.Add(new SettingBinding<T>(this, control, spec, comparer));
    }

    public bool Commit()
    {
        if (!_isDirty)
        {
            return false;
        }

        List<ISettingBinding> pending = [];
        for (int i = 0; i < _bindings.Count; i++)
        {
            if (_bindings[i].HasPendingChange)
            {
                pending.Add(_bindings[i]);
            }
        }

        SetDirty(false);

        for (int i = 0; i < pending.Count; i++)
        {
            pending[i].Commit();
        }

        return true;
    }

    public void Revert()
    {
        if (!_isDirty)
        {
            return;
        }

        _suppressDirty = true;
        try
        {
            for (int i = 0; i < _bindings.Count; i++)
            {
                _bindings[i].Revert();
            }
        }
        finally
        {
            _suppressDirty = false;
        }

        SetDirty(false);
    }

    public void Refresh()
    {
        _isRefreshing = true;
        _suppressDirty = true;
        try
        {
            for (int i = 0; i < _bindings.Count; i++)
            {
                _bindings[i].Refresh();
            }
        }
        finally
        {
            _isRefreshing = false;
            _suppressDirty = false;
        }
    }

    public void Clear()
    {
        OnDirtyChanged = null;

        for (int i = 0; i < _bindings.Count; i++)
        {
            _bindings[i].Detach();
        }

        _bindings.Clear();
        _isDirty = false;
    }

    private void MarkDirty()
    {
        // Sticky dirty flag matches vanilla Panel_OptionsMenu behavior.
        if (_suppressDirty || _isDirty)
        {
            return;
        }

        SetDirty(true);
    }

    private void SetDirty(bool dirty)
    {
        if (_isDirty == dirty)
        {
            return;
        }

        _isDirty = dirty;
        OnDirtyChanged?.Invoke(_isDirty);
    }
}
