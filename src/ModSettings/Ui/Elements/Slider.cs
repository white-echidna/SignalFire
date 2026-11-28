using System;

using MelonLoader;
using UnityEngine;

namespace ModSettings.Ui;

#pragma warning disable IDE0031

internal sealed class Slider : Element
{
    private static readonly MelonLogger.Instance Logger = new(nameof(Slider));

    private readonly Il2Cpp.UISlider? _uiSlider;
    private readonly Il2Cpp.UILabel? _valueLabel;

    private float _min = 0f;
    private float _max = 1f;
    private string _format = "{0:F1}";
    private float _lastNotifiedValue;
    private bool _suppressEvents;

    public float Value => Mathf.Lerp(_min, _max, _uiSlider != null ? _uiSlider.value : 0f);
    public event Action<float>? OnChanged;

    public Slider(GameObject parent, SliderStyle style, int layer)
        : base(parent, "Slider", layer)
    {
        Root.transform.localPosition = new Vector3(style.OffsetX, 0f, 0f);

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

    public void Configure(float min, float max, float initialValue, int steps = 0, string format = "{0:F1}")
    {
        _min = min;
        _max = max;
        _format = format;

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
            _valueLabel.text = string.Format(_format, Value);
        }
    }
}
