using UnityEngine;

namespace ModSettings.Ui;

internal readonly record struct MenuRepeatTiming(
    float FirstDelay,
    float Delay,
    float AfterFive,
    float AfterFifteen,
    float Deadzone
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
/// Handles stepped input repeat for lists and combo boxes.
/// </summary>
internal sealed class MenuInputRepeater(MenuRepeatTiming timing)
{
    private int _heldDir;
    private float _holdElapsed;
    private float _nextStepAt;
    private int _repeatCount;

    public int Poll(int rawDir, float deltaTime)
    {
        if (rawDir == 0)
        {
            Reset();
            return 0;
        }

        if (rawDir != _heldDir)
        {
            _heldDir = rawDir;
            _holdElapsed = 0f;
            _repeatCount = 0;
            _nextStepAt = timing.FirstDelay;
            return rawDir;
        }

        _holdElapsed += deltaTime;
        if (_holdElapsed < _nextStepAt)
        {
            return 0;
        }

        _repeatCount++;

        float delay;
        if (_repeatCount < 5)
        {
            delay = timing.Delay;
        }
        else if (_repeatCount < 15)
        {
            delay = timing.AfterFive;
        }
        else
        {
            delay = timing.AfterFifteen;
        }

        _nextStepAt = _holdElapsed + delay;
        return rawDir;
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
/// Handles linear input repeat for sliders.
/// </summary>
internal sealed class SliderInputRepeater(SliderRepeatTiming timing)
{
    private int _heldDir;
    private float _holdElapsed;
    private float _nextStepAt;

    public int Poll(int rawDir, float deltaTime)
    {
        if (rawDir == 0)
        {
            Reset();
            return 0;
        }

        if (rawDir != _heldDir)
        {
            _heldDir = rawDir;
            _holdElapsed = 0f;
            _nextStepAt = timing.InitialInterval;
            return rawDir;
        }

        _holdElapsed += deltaTime;
        if (_holdElapsed < _nextStepAt)
        {
            return 0;
        }

        float t = timing.TimeToMaxSpeed > 0f
            ? Mathf.Clamp01(_holdElapsed / timing.TimeToMaxSpeed)
            : 1f;

        float interval = Mathf.Lerp(timing.InitialInterval, timing.MinInterval, t);
        _nextStepAt = _holdElapsed + interval;
        return rawDir;
    }

    public void Reset()
    {
        _heldDir = 0;
        _holdElapsed = 0f;
        _nextStepAt = 0f;
    }
}
