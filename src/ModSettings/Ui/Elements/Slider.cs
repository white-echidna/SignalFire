using MelonLoader;
using UnityEngine;

using ModSettings.Ui.Styles;

#pragma warning disable IDE0031

namespace ModSettings.Ui.Elements;

internal sealed class Slider : Element
{
    private static readonly MelonLogger.Instance Logger = new(nameof(Slider));

    private readonly Il2Cpp.UISlider? _uiSlider;
    private readonly Il2Cpp.UILabel? _valueLabel;
    private readonly SliderInputRepeater _repeater;
    private readonly int _defaultSteps;

    private float _min = 0f;
    private float _max = 1f;
    private string _format = "{0:F1}";
    private Func<float, string>? _formatter;
    private float _lastNotifiedValue;
    private bool _suppressEvents;

    public float Value => Mathf.Lerp(_min, _max, _uiSlider != null ? _uiSlider.value : 0f);
    public event Action<float>? OnChanged;

    public Slider(GameObject parent, SliderStyle style, SliderRepeatTiming repeatTiming, int layer)
        : base(parent, "Slider", layer)
    {
        _repeater = new SliderInputRepeater(repeatTiming);
        _defaultSteps = Math.Max(2, style.DefaultSteps);

        Root.transform.localPosition = new Vector3(style.SlotOffset.x, style.SlotOffset.y, 0f);

        if (style.Prefab == null)
        {
            Logger.Warning("SliderStyle.Prefab is null.");
            return;
        }

        GameObject spawned = Il2Cpp.NGUITools.AddChild(Root, style.Prefab);
        SetLayerRecursive(spawned, layer);

        _uiSlider = spawned.GetComponentInChildren<Il2Cpp.UISlider>(true);
        _valueLabel = spawned.GetComponentInChildren<Il2Cpp.UILabel>(true);

        if (_uiSlider != null)
        {
            Il2Cpp.EventDelegate.Set(_uiSlider.onChange, new Action(HandleSliderChange));
        }
    }

    public void Configure(
        float min,
        float max,
        float initialValue,
        int steps = 0,
        string format = "{0:F1}",
        Func<float, string>? formatter = null
    )
    {
        _min = min;
        _max = max;
        _format = format;
        _formatter = formatter;

        if (_uiSlider == null)
        {
            return;
        }

        _suppressEvents = true;
        _uiSlider.numberOfSteps = steps;
        _uiSlider.value = Mathf.Approximately(_max, _min)
            ? 0f
            : Mathf.Clamp01((initialValue - _min) / (_max - _min));
        _lastNotifiedValue = Value;
        _suppressEvents = false;

        RefreshLabel();
    }

    public void HandleHorizontalInput(int rawDir, float deltaTime)
    {
        int step = _repeater.Poll(rawDir, deltaTime);
        if (step != 0)
        {
            Step(step);
        }
    }

    public void ResetInput()
    {
        _repeater.Reset();
    }

    public void Step(int delta)
    {
        if (_uiSlider == null || delta == 0)
        {
            return;
        }

        float stepSize = _uiSlider.numberOfSteps > 1
            ? 1f / (_uiSlider.numberOfSteps - 1)
            : 1f / (_defaultSteps - 1);

        float next = Mathf.Clamp01(_uiSlider.value + delta * stepSize);
        if (!Mathf.Approximately(next, _uiSlider.value))
        {
            _uiSlider.value = next;
        }
    }

    private void HandleSliderChange()
    {
        float current = Value;
        RefreshLabel();

        if (!_suppressEvents && !Mathf.Approximately(current, _lastNotifiedValue))
        {
            _lastNotifiedValue = current;
            OnChanged?.Invoke(current);
        }
    }

    private void RefreshLabel()
    {
        if (_valueLabel != null)
        {
            _valueLabel.text = _formatter != null
                ? _formatter(Value)
                : string.Format(_format, Value);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            OnChanged = null;
            _formatter = null;
            _repeater.Reset();

            if (_uiSlider != null && _uiSlider.onChange != null)
            {
                _uiSlider.onChange.Clear();
            }
        }

        base.Dispose(disposing);
    }
}
