namespace ModSettings.Ui.Models;

internal sealed class SliderOptions
{
    public float Min { get; }
    public float Max { get; }
    public float InitialValue { get; }
    public int Steps { get; }
    public Func<float, string> Formatter { get; }

    public SliderOptions(
        float min,
        float max,
        float initialValue,
        int steps = 0,
        string format = "{0:F1}",
        Func<float, string>? formatter = null
    )
    {
        if (min > max)
        {
            throw new ArgumentOutOfRangeException(nameof(min), "min must be less than or equal to max.");
        }

        Min = min;
        Max = max;
        InitialValue = initialValue;
        Steps = Math.Max(0, steps);

        string resolvedFormat = format ?? "{0:F1}";
        Formatter = formatter ?? (v => string.Format(resolvedFormat, v));
    }
}

internal sealed class SliderModel(
    SliderOptions options,
    int defaultSteps
) : ValueModel<float>(ResolveInitialValue(options))
{
    private readonly float _min = options.Min;
    private readonly float _max = options.Max;
    private readonly int _defaultSteps = Math.Max(2, defaultSteps);
    private readonly Func<float, string> _formatter = options.Formatter;

    internal int Steps { get; } = options.Steps;
    internal float NormalizedValue => Normalize(Value, _min, _max, Steps);
    internal string FormattedValue => _formatter(Value);

    public override void SetValue(float value)
    {
        float normalized = Normalize(value, _min, _max, Steps);
        Commit(Denormalize(normalized, _min, _max));
    }

    internal void SetNormalized(float normalized)
    {
        float snapped = SnapNormalized(normalized, Steps);
        Commit(Denormalize(snapped, _min, _max));
    }

    public override void Step(int delta)
    {
        if (delta == 0)
        {
            return;
        }

        int effectiveSteps = Steps > 1 ? Steps : _defaultSteps;
        int maxStep = effectiveSteps - 1;
        int currentStep = (int)MathF.Round(NormalizedValue * maxStep);
        int nextStep = Math.Clamp(currentStep + delta, 0, maxStep);

        SetNormalized((float)nextStep / maxStep);
    }

    protected override bool ValuesEqual(float a, float b)
    {
        float scale = MathF.Max(1f, MathF.Max(MathF.Abs(a), MathF.Abs(b)));
        return MathF.Abs(a - b) <= 1e-6f * scale;
    }

    private static float ResolveInitialValue(SliderOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        float normalized = Normalize(options.InitialValue, options.Min, options.Max, options.Steps);
        return Denormalize(normalized, options.Min, options.Max);
    }

    private static float Normalize(float value, float min, float max, int steps)
    {
        if (MathF.Abs(max - min) <= 1e-6f)
        {
            return 0f;
        }

        return SnapNormalized((value - min) / (max - min), steps);
    }

    private static float SnapNormalized(float normalized, int steps)
    {
        float clamped = Math.Clamp(normalized, 0f, 1f);
        if (steps <= 1)
        {
            return clamped;
        }

        int maxStep = steps - 1;
        return MathF.Round(clamped * maxStep) / maxStep;
    }

    private static float Denormalize(float normalized, float min, float max)
        => min + (max - min) * Math.Clamp(normalized, 0f, 1f);
}
