namespace ModSettings.Ui.Models;

internal abstract class ValueModel<T>(T initialValue)
{
    public T Value { get; private set; } = initialValue;

    public event Action<T>? OnChanged;

    public abstract void SetValue(T value);
    public abstract void Step(int delta);

    internal void ClearListeners() => OnChanged = null;

    protected void Commit(T next)
    {
        if (ValuesEqual(next, Value))
        {
            return;
        }

        Value = next;
        OnChanged?.Invoke(Value);
    }

    protected virtual bool ValuesEqual(T a, T b)
        => EqualityComparer<T>.Default.Equals(a, b);
}
