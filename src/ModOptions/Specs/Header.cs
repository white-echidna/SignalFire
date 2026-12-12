namespace ModOptions.Specs;

/// <summary>
/// Represents the identity and display metadata of a specification node.
/// </summary>
public sealed record HeaderSpec
{
    public required string Id
    {
        get;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value, nameof(Id));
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
}
