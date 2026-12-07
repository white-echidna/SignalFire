namespace ModSettings.Specs;

public abstract record SettingItemSpec;

public sealed record SectionHeaderSpec : SettingItemSpec
{
    public string Title { get; }

    public SectionHeaderSpec(string title)
    {
        ArgumentNullException.ThrowIfNull(title);
        Title = title;
    }
}

public abstract record ValueSettingSpec : SettingItemSpec
{
    public string Id { get; }
    public string Title { get; }
    public string? Description { get; }

    protected ValueSettingSpec(string id, string title, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Setting id cannot be null or whitespace.", nameof(id));
        }

        ArgumentNullException.ThrowIfNull(title);

        Id = id;
        Title = title;
        Description = description;
    }
}

public abstract record ValueSettingSpec<T> : ValueSettingSpec
{
    public Func<T> Get { get; }
    public Action<T> Set { get; }
    public Action<T>? OnPreview { get; }

    protected ValueSettingSpec(
        string id,
        string title,
        Func<T> get,
        Action<T> set,
        string? description = null,
        Action<T>? onPreview = null
    ) : base(id, title, description)
    {
        ArgumentNullException.ThrowIfNull(get);
        ArgumentNullException.ThrowIfNull(set);

        Get = get;
        Set = set;
        OnPreview = onPreview;
    }
}

public sealed record ChoiceSettingSpec : ValueSettingSpec<int>
{
    private static readonly IReadOnlyList<string> OnOffChoices = Array.AsReadOnly([
        "GAMEPLAY_Off",
        "GAMEPLAY_On",
    ]);

    public IReadOnlyList<string> Choices { get; }

    public ChoiceSettingSpec(
        string id,
        string title,
        IReadOnlyList<string> choices,
        Func<int> get,
        Action<int> set,
        string? description = null,
        Action<int>? onPreview = null
    ) : base(id, title, get, set, description, onPreview)
    {
        ArgumentNullException.ThrowIfNull(choices);

        if (choices.Count == 0)
        {
            throw new ArgumentException("ChoiceSettingSpec requires at least one choice.", nameof(choices));
        }

        Choices = choices;
    }

    public static ChoiceSettingSpec Toggle(
        string id,
        string title,
        Func<bool> get,
        Action<bool> set,
        string? description = null,
        Action<bool>? onPreview = null
    )
    {
        ArgumentNullException.ThrowIfNull(get);
        ArgumentNullException.ThrowIfNull(set);

        return new ChoiceSettingSpec(
            id: id,
            title: title,
            choices: OnOffChoices,
            get: () => get() ? 1 : 0,
            set: i => set(i != 0),
            description: description,
            onPreview: onPreview is not null ? i => onPreview(i != 0) : null
        );
    }
}

public sealed record SliderSettingSpec : ValueSettingSpec<float>
{
    public float Min { get; }
    public float Max { get; }
    public int Steps { get; }
    public string Format { get; }
    public Func<float, string>? Formatter { get; }

    public SliderSettingSpec(
        string id,
        string title,
        float min,
        float max,
        Func<float> get,
        Action<float> set,
        int steps = 0,
        string format = "{0:F1}",
        Func<float, string>? formatter = null,
        string? description = null,
        Action<float>? onPreview = null
    ) : base(id, title, get, set, description, onPreview)
    {
        if (min > max)
        {
            throw new ArgumentOutOfRangeException(
                nameof(min),
                $"Min ({min}) cannot be greater than Max ({max})."
            );
        }

        Min = min;
        Max = max;
        Steps = Math.Max(0, steps);
        Format = format ?? "{0:F1}";
        Formatter = formatter;
    }

    public static SliderSettingSpec Int(
        string id,
        string title,
        int min,
        int max,
        Func<int> get,
        Action<int> set,
        string format = "{0:F0}",
        Func<int, string>? formatter = null,
        string? description = null,
        Action<int>? onPreview = null
    )
    {
        ArgumentNullException.ThrowIfNull(get);
        ArgumentNullException.ThrowIfNull(set);

        if (min > max)
        {
            throw new ArgumentOutOfRangeException(
                nameof(min),
                $"Min ({min}) cannot be greater than Max ({max})."
            );
        }

        long rangeSteps = (long)max - min + 1;
        int steps = (int)Math.Clamp(rangeSteps, 2L, int.MaxValue);

        return new SliderSettingSpec(
            id: id,
            title: title,
            min: min,
            max: max,
            get: () => get(),
            set: v => set((int)MathF.Round(v)),
            steps: steps,
            format: format,
            formatter: formatter is not null ? v => formatter((int)MathF.Round(v)) : null,
            description: description,
            onPreview: onPreview is not null ? v => onPreview((int)MathF.Round(v)) : null
        );
    }

    public static SliderSettingSpec Float(
        string id,
        string title,
        float min,
        float max,
        Func<float> get,
        Action<float> set,
        int steps = 0,
        string format = "{0:F1}",
        Func<float, string>? formatter = null,
        string? description = null,
        Action<float>? onPreview = null
    ) => new(
        id: id,
        title: title,
        min: min,
        max: max,
        get: get,
        set: set,
        steps: steps,
        format: format,
        formatter: formatter,
        description: description,
        onPreview: onPreview
    );
}
