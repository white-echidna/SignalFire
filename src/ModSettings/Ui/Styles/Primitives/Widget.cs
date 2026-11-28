namespace ModSettings.Ui;

internal record WidgetStyle(
    int Width,
    int Height,
    UnityEngine.Color Color,
    int Depth,
    Il2Cpp.UIWidget.Pivot Pivot
)
{
    public static WidgetStyle From(Il2Cpp.UIWidget source) => new(
        source.width,
        source.height,
        source.color,
        source.depth,
        source.pivot
    );

    public void ApplyTo(Il2Cpp.UIWidget target)
    {
        target.width = Width;
        target.height = Height;
        target.color = Color;
        target.depth = Depth;
        target.pivot = Pivot;
    }
}
