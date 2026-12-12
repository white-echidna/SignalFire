namespace ModSettings.Ui.Models;

internal sealed class ChoiceModel : ValueModel<int>
{
    private readonly string[] _items;

    internal string Selected => _items[Value];

    public ChoiceModel(IEnumerable<string> items, int initialIndex = 0)
        : this(CopyItems(items), initialIndex)
    {
    }

    private ChoiceModel(string[] items, int initialIndex)
        : base(Math.Clamp(initialIndex, 0, items.Length - 1))
    {
        _items = items;
    }

    public override void SetValue(int value)
        => Commit(Math.Clamp(value, 0, _items.Length - 1));

    public override void Step(int delta)
    {
        if (_items.Length <= 1 || delta == 0)
        {
            return;
        }

        int count = _items.Length;
        int next = ((Value + delta) % count + count) % count;

        Commit(next);
    }

    private static string[] CopyItems(IEnumerable<string> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        List<string> list = [];
        foreach (string item in items)
        {
            list.Add(item ?? string.Empty);
        }

        return [.. list];
    }
}
