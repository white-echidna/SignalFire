namespace ModSettings.Specs;

public abstract record SettingItemSpec;

public sealed record SectionHeaderSpec(
    string Title
) : SettingItemSpec;

public abstract record ValueSettingSpec(
    string Id,
    string Title,
    string? Description = null
) : SettingItemSpec;

public sealed record ChoiceSettingSpec(
    string Id,
    string Title,
    IReadOnlyList<string> Choices,
    Func<int> Get,
    Action<int> Set,
    string? Description = null,
    Action<int>? OnPreview = null
) : ValueSettingSpec(Id, Title, Description)
{
    private static readonly IReadOnlyList<string> OnOffChoices = Array.AsReadOnly([
        "GAMEPLAY_Off",
        "GAMEPLAY_On",
    ]);

    public static ChoiceSettingSpec Toggle(
        string Id,
        string Title,
        Func<bool> Get,
        Action<bool> Set,
        string? Description = null,
        Action<bool>? OnPreview = null
    ) => new(
        Id: Id,
        Title: Title,
        Choices: OnOffChoices,
        Get: () => Get() ? 1 : 0,
        Set: i => Set(i != 0),
        Description: Description,
        OnPreview: OnPreview != null ? i => OnPreview(i != 0) : null
    );
}

public sealed record SliderSettingSpec(
    string Id,
    string Title,
    float Min,
    float Max,
    Func<float> Get,
    Action<float> Set,
    int Steps = 0,
    string Format = "{0:F1}",
    string? Description = null,
    Action<float>? OnPreview = null
) : ValueSettingSpec(Id, Title, Description)
{
    public static SliderSettingSpec Int(
        string Id,
        string Title,
        int Min,
        int Max,
        Func<int> Get,
        Action<int> Set,
        string Format = "{0:F0}",
        string? Description = null,
        Action<int>? OnPreview = null
    )
    {
        if (Min > Max)
        {
            throw new ArgumentException($"Min ({Min}) cannot be greater than Max ({Max}).");
        }

        return new(
            Id: Id,
            Title: Title,
            Min: Min,
            Max: Max,
            Get: () => Get(),
            Set: v => Set((int)MathF.Round(v)),
            Steps: Math.Max(2, Max - Min + 1),
            Format: Format,
            Description: Description,
            OnPreview: OnPreview != null ? v => OnPreview((int)MathF.Round(v)) : null
        );
    }

    public static SliderSettingSpec Float(
        string Id,
        string Title,
        float Min,
        float Max,
        Func<float> Get,
        Action<float> Set,
        string Format = "{0:F2}",
        string? Description = null,
        Action<float>? OnPreview = null
    )
    {
        if (Min > Max)
        {
            throw new ArgumentException($"Min ({Min}) cannot be greater than Max ({Max}).");
        }

        return new(
            Id: Id,
            Title: Title,
            Min: Min,
            Max: Max,
            Get: Get,
            Set: Set,
            Steps: 0,
            Format: Format,
            Description: Description,
            OnPreview: OnPreview
        );
    }
}
