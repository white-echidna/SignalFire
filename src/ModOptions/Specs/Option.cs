namespace ModOptions.Specs;

/// <summary>
/// Describes a visual section header dividing groups of options in an option list.
/// </summary>
public sealed record SectionSpec
{
    public required string Title
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(Title));
            field = value;
        }
    }
}

public readonly union ChoiceSpec(ComboBoxSpec, ToggleSpec)
{
    public HeaderSpec Header() =>
        this switch
        {
            ComboBoxSpec spec => spec.Header,
            ToggleSpec spec => spec.Header,
        };
}

/// <summary>
/// Describes a cyclic choice selector (combo box) option.
/// </summary>
public sealed record ComboBoxSpec
{
    public required HeaderSpec Header
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(Header));
            field = value;
        }
    }

    public required BindingSpec<int> Binding
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(Binding));
            field = value;
        }
    }

    public required IReadOnlyList<string> Choices
    {
        get;
        init
        {
            CollectionGuard.ThrowIfNullOrEmpty(value, nameof(Choices));
            CollectionGuard.ThrowIfContainsNull(value, nameof(Choices));
            field = value;
        }
    }
}

/// <summary>
/// Describes a boolean toggle (on/off) option.
/// </summary>
public sealed record ToggleSpec
{
    public required HeaderSpec Header
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(Header));
            field = value;
        }
    }

    public required BindingSpec<bool> Binding
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(Binding));
            field = value;
        }
    }
}

/// <summary>
/// Represents a validated inclusive range [<see cref="Min"/>, <see cref="Max"/>].
/// </summary>
public sealed record RangeSpec<T> where T : IComparable<T>
{
    public T Min { get; }
    public T Max { get; }

    public RangeSpec(T min, T max)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(min, max, nameof(min));

        Min = min;
        Max = max;
    }
}

public readonly union SliderSpec(
    IntSliderSpec,
    FloatSliderSpec
)
{
    public HeaderSpec Header() =>
        this switch
        {
            IntSliderSpec spec => spec.Header,
            FloatSliderSpec spec => spec.Header,
        };
}

/// <summary>
/// Describes a discrete integer range slider option.
/// </summary>
public sealed record IntSliderSpec
{
    public required HeaderSpec Header
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(Header));
            field = value;
        }
    }

    public required BindingSpec<int> Binding
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(Binding));
            field = value;
        }
    }

    public required RangeSpec<int> Range
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(Range));
            field = value;
        }
    }

    public Func<int, string>? Format { get; init; }
}

/// <summary>
/// Describes a floating-point range slider option.
/// </summary>
public sealed record FloatSliderSpec
{
    public required HeaderSpec Header
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(Header));
            field = value;
        }
    }

    public required BindingSpec<float> Binding
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(Binding));
            field = value;
        }
    }

    public required RangeSpec<float> Range
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(Range));
            NumberGuard.ThrowIfNotFinite(value.Min, nameof(Range));
            NumberGuard.ThrowIfNotFinite(value.Max, nameof(Range));
            field = value;
        }
    }

    public Func<float, string>? Format { get; init; }
}
