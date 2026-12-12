namespace ModOptions.Specs;

/// <summary>
/// Encapsulates the getter, setter, and optional live-preview callbacks for an option.
/// </summary>
public sealed record BindingSpec<T>
{
    public required Func<T> Get
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(Get));
            field = value;
        }
    }

    public required Action<T> Set
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(Set));
            field = value;
        }
    }

    public Action<T>? OnPreview { get; init; }

    internal BindingSpec<TOut> Map<TOut>(
        Func<T, TOut> forward,
        Func<TOut, T> backward
    )
    {
        BindingSpec<TOut> mapped = new()
        {
            Get = () => forward(Get()),
            Set = v => Set(backward(v))
        };

        if (OnPreview is not null)
        {
            mapped = mapped with { OnPreview = v => OnPreview(backward(v)) };
        }

        return mapped;
    }
}
