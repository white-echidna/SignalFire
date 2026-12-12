using UnityEngine;

using ModSettings.Ui.Models;

namespace ModSettings.Ui.Elements;

internal abstract class Control : Element
{
    private readonly InputRepeater _repeater;

    protected Control(GameObject root, InputRepeater repeater)
        : base(root)
    {
        ArgumentNullException.ThrowIfNull(repeater);
        _repeater = repeater;
    }

    protected Control(
        GameObject parent,
        string name,
        InputRepeater repeater,
        int? layer = null
    ) : base(parent, name, layer)
    {
        ArgumentNullException.ThrowIfNull(repeater);
        _repeater = repeater;
    }

    public void HandleInput(int rawDir, float deltaTime)
    {
        if (IsDisposed)
        {
            return;
        }

        int step = _repeater.Poll(rawDir, deltaTime);
        if (step != 0)
        {
            Step(step);
        }
    }

    public void ResetInput() => _repeater.Reset();

    public abstract void Step(int delta);
}

internal abstract class Control<T> : Control
{
    private readonly ValueModel<T> _model;

    public T Value => _model.Value;

    public event Action<T>? OnChanged
    {
        add
        {
            if (!IsDisposed)
            {
                _model.OnChanged += value;
            }
        }
        remove => _model.OnChanged -= value;
    }

    protected Control(
        GameObject root,
        ValueModel<T> model,
        InputRepeater repeater
    ) : base(root, repeater)
    {
        ArgumentNullException.ThrowIfNull(model);
        _model = model;
    }

    protected Control(
        GameObject parent,
        string name,
        ValueModel<T> model,
        InputRepeater repeater,
        int? layer = null
    ) : base(parent, name, repeater, layer)
    {
        ArgumentNullException.ThrowIfNull(model);
        _model = model;
    }

    public void SetValue(T value)
    {
        if (!IsDisposed)
        {
            _model.SetValue(value);
        }
    }

    public sealed override void Step(int delta)
    {
        if (!IsDisposed)
        {
            _model.Step(delta);
        }
    }

    protected sealed override void OnDispose()
    {
        _model.ClearListeners();
        OnControlDispose();
    }

    protected virtual void OnControlDispose() { }
}
