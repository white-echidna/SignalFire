namespace ModOptions.Specs;

public sealed record NavigationItemSpec
{
    public required string TargetPage
    {
        get;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value, nameof(TargetPage));
            field = value;
        }
    }

    public Action? OnClick { get; init; }

    public string? SecondaryText { get; init; }
}

public sealed record ActionItemSpec
{
    public required Action OnClick
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(OnClick));
            field = value;
        }
    }

    public required string Title
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(Title));
            field = value;
        }
    }

    public string? Description { get; init; }

    public string? SecondaryText { get; init; }
}
