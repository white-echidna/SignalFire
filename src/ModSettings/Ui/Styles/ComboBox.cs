namespace ModSettings.Ui;

internal sealed record ComboBoxStyle(
    LabelStyle? Value = null,
    SpriteStyle? ArrowLeft = null,
    SpriteStyle? ArrowRight = null,
    float ArrowHalfSpreadX = 120f
)
{
    public static readonly ComboBoxStyle Empty = new();
}
