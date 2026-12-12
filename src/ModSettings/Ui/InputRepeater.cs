namespace ModSettings.Ui;

internal readonly record struct MenuRepeatTiming(
    float FirstDelay,
    float Delay,
    float AfterFive,
    float AfterFifteen,
    float Deadzone // TODO: Move to input reader if unused by repeater
)
{
    public static readonly MenuRepeatTiming Default = new(
        FirstDelay: 0.5f,
        Delay: 0.2f,
        AfterFive: 0.1f,
        AfterFifteen: 0.02f,
        Deadzone: 0.25f
    );
}

internal readonly record struct SliderRepeatTiming(
    float InitialInterval,
    float MinInterval,
    float TimeToMaxSpeed
)
{
    public static readonly SliderRepeatTiming Default = new(
        InitialInterval: 0.1f,
        MinInterval: 0.01f,
        TimeToMaxSpeed: 1f
    );
}

/// <summary>
/// Base state machine for directional hold-to-repeat input.
/// </summary>
internal abstract class InputRepeater
{
    private int _heldDir;
    private float _holdElapsed;
    private float _nextStepAt;
    private int _repeatCount;

    protected abstract float InitialDelay { get; }

    protected abstract float NextInterval(int repeatCount, float holdElapsed);

    public int Poll(int rawDir, float deltaTime)
    {
        int dir = Math.Sign(rawDir);
        if (dir == 0)
        {
            Reset();
            return 0;
        }

        if (dir != _heldDir)
        {
            _heldDir = dir;
            _holdElapsed = 0f;
            _repeatCount = 0;
            _nextStepAt = InitialDelay;
            return dir;
        }

        if (deltaTime > 0f)
        {
            _holdElapsed += deltaTime;
        }

        if (_holdElapsed < _nextStepAt)
        {
            return 0;
        }

        _repeatCount++;
        _nextStepAt = _holdElapsed + NextInterval(_repeatCount, _holdElapsed);
        return dir;
    }

    public void Reset()
    {
        _heldDir = 0;
        _holdElapsed = 0f;
        _nextStepAt = 0f;
        _repeatCount = 0;
    }
}

/// <summary>
/// Handles stepped input repeat for lists and combo boxes.
/// </summary>
internal sealed class MenuInputRepeater(MenuRepeatTiming timing) : InputRepeater
{
    public MenuInputRepeater() : this(MenuRepeatTiming.Default) { }

    protected override float InitialDelay => timing.FirstDelay;

    protected override float NextInterval(int repeatCount, float holdElapsed)
        => repeatCount switch
        {
            < 5 => timing.Delay,
            < 15 => timing.AfterFive,
            _ => timing.AfterFifteen
        };
}

/// <summary>
/// Handles linear input repeat for sliders.
/// </summary>
internal sealed class SliderInputRepeater(SliderRepeatTiming timing) : InputRepeater
{
    public SliderInputRepeater() : this(SliderRepeatTiming.Default) { }

    protected override float InitialDelay => timing.InitialInterval;

    protected override float NextInterval(int repeatCount, float holdElapsed)
    {
        float t = timing.TimeToMaxSpeed > 0f
            ? Math.Clamp(holdElapsed / timing.TimeToMaxSpeed, 0f, 1f)
            : 1f;

        return timing.InitialInterval + (timing.MinInterval - timing.InitialInterval) * t;
    }
}
