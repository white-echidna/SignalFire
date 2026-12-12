using MelonLoader;
using UnityEngine;

using ModSettings.Ui.Models;
using ModSettings.Ui.Styles;

namespace ModSettings.Ui.Elements;

internal sealed class Slider : Control<float>
{
    // TODO: Consider routing through a single shared mod logger.
    private static readonly MelonLogger.Instance Logger = new($"ModSettings.{nameof(Slider)}");

    private readonly SliderModel _model;
    private readonly Il2Cpp.UISlider _slider;
    private readonly Il2Cpp.UILabel? _valueLabel;

    private bool _suppressEvents;

    private Slider(
        GameObject root,
        SliderModel model,
        Il2Cpp.UISlider slider,
        Il2Cpp.UILabel? valueLabel,
        SliderRepeatTiming repeatTiming
    ) : base(root, model, new SliderInputRepeater(repeatTiming))
    {
        _model = model;
        _slider = slider;
        _valueLabel = valueLabel;

        _slider.numberOfSteps = _model.Steps;
        Il2Cpp.EventDelegate.Set(_slider.onChange, new Action(HandleSliderChange));

        _model.OnChanged += OnModelChanged;
        SyncView();
    }

    public static Slider? TryCreate(
        GameObject parent,
        SliderOptions options,
        SliderStyle style,
        SliderRepeatTiming repeatTiming,
        int? layer = null
    )
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(style);

        if (style.Prefab == null)
        {
            return null;
        }

        GameObject root = CreateChild(parent, "Slider", layer);
        root.transform.localPosition = new Vector3(style.SlotOffset.x, style.SlotOffset.y, 0f);

        GameObject spawned = Il2Cpp.NGUITools.AddChild(root, style.Prefab);
        SetLayerRecursive(spawned, root.layer);

        Il2Cpp.UISlider? slider = spawned.GetComponentInChildren<Il2Cpp.UISlider>(true);
        if (slider == null)
        {
            Logger.Warning("SliderStyle.Prefab does not contain a UISlider component.");
            Il2Cpp.NGUITools.Destroy(root);
            return null;
        }

        Il2Cpp.UILabel? valueLabel = spawned.GetComponentInChildren<Il2Cpp.UILabel>(true);
        SliderModel model = new(options, style.DefaultSteps);

        return new Slider(
            root,
            model,
            slider,
            valueLabel,
            repeatTiming
        );
    }

    protected override void OnControlDispose()
    {
        if (_slider != null && _slider.onChange != null)
        {
            _slider.onChange.Clear();
        }
    }

    private void OnModelChanged(float _) => SyncView();

    private void HandleSliderChange()
    {
        if (_suppressEvents || IsDisposed || _slider == null)
        {
            return;
        }

        _model.SetNormalized(_slider.value);
    }

    private void SyncView()
    {
        if (IsDisposed || _slider == null)
        {
            return;
        }

        float normalized = _model.NormalizedValue;
        if (!Mathf.Approximately(_slider.value, normalized))
        {
            _suppressEvents = true;
            try
            {
                _slider.value = normalized;
            }
            finally
            {
                _suppressEvents = false;
            }
        }

        if (_valueLabel != null)
        {
            _valueLabel.text = _model.FormattedValue;
        }
    }
}
