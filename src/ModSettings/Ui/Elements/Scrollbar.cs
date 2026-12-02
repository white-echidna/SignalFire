using MelonLoader;
using UnityEngine;

using ModSettings.Ui.Styles;

#pragma warning disable IDE0031

namespace ModSettings.Ui.Elements;

internal sealed class Scrollbar : Element
{
    private static readonly MelonLogger.Instance Logger = new(nameof(Scrollbar));

    private readonly Il2Cpp.UISlider? _slider;
    private readonly Il2Cpp.ScrollbarThumbResizer? _thumbResizer;
    private readonly List<Il2Cpp.UIButton> _stepButtons = [];

    private float _lastNotifiedValue;
    private bool _suppressEvents;

    public float Value => _slider != null ? Mathf.Clamp01(_slider.value) : 0f;
    public event Action<float>? OnValueChanged;
    public event Action<int>? OnStepRequested;

    public Scrollbar(GameObject parent, ScrollbarStyle style, int height, int layer)
        : base(parent, "Scrollbar", layer)
    {
        if (style.Prefab == null)
        {
            Logger.Warning("ScrollbarStyle.Prefab is null.");
            SetActive(false);
            return;
        }

        GameObject spawned = Il2Cpp.NGUITools.AddChild(Root, style.Prefab);
        SetLayerRecursive(spawned, layer);

        _slider = spawned.GetComponentInChildren<Il2Cpp.UISlider>(true);
        _thumbResizer = spawned.GetComponentInChildren<Il2Cpp.ScrollbarThumbResizer>(true);

        if (_slider == null)
        {
            Logger.Warning("UISlider component is missing on Scrollbar prefab.");
            SetActive(false);
            return;
        }

        float originalHeight = _slider.backgroundWidget != null
            ? _slider.backgroundWidget.height
            : height;

        if (_slider.backgroundWidget != null)
        {
            _slider.backgroundWidget.height = height;
            Il2Cpp.NGUITools.UpdateWidgetCollider(_slider.backgroundWidget.gameObject);
        }

        if (_slider.foregroundWidget != null)
        {
            _slider.foregroundWidget.height = height;
            Il2Cpp.NGUITools.UpdateWidgetCollider(_slider.foregroundWidget.gameObject);
        }

        ConfigureStepButtons(spawned, (height - originalHeight) * 0.5f);

        Il2Cpp.EventDelegate.Set(_slider.onChange, new Action(HandleChange));

        SetActive(false);
    }

    private void ConfigureStepButtons(GameObject spawned, float halfHeightDelta)
    {
        var buttons = spawned.GetComponentsInChildren<Il2Cpp.UIButton>(true);
        Transform? sliderTransform = _slider != null ? _slider.transform : null;

        for (int i = 0; i < buttons.Length; i++)
        {
            Il2Cpp.UIButton btn = buttons[i];
            if (sliderTransform != null && btn.transform.IsChildOf(sliderTransform))
            {
                continue;
            }

            Vector3 pos = btn.transform.localPosition;
            if (pos.y > 0f)
            {
                btn.transform.localPosition = new Vector3(pos.x, pos.y + halfHeightDelta, pos.z);
                Il2Cpp.EventDelegate.Set(btn.onClick, new Action(() => OnStepRequested?.Invoke(-1)));
                _stepButtons.Add(btn);
            }
            else if (pos.y < 0f)
            {
                btn.transform.localPosition = new Vector3(pos.x, pos.y - halfHeightDelta, pos.z);
                Il2Cpp.EventDelegate.Set(btn.onClick, new Action(() => OnStepRequested?.Invoke(+1)));
                _stepButtons.Add(btn);
            }
        }
    }

    public void SetRange(float viewportSize, float contentSize)
    {
        if (_slider == null || viewportSize <= 0f)
        {
            SetActive(false);
            return;
        }

        int viewportInt = Mathf.RoundToInt(viewportSize);
        int contentInt = Mathf.CeilToInt(contentSize);
        bool needsScroll = contentInt > viewportInt;

        SetActive(needsScroll);

        if (!needsScroll)
        {
            return;
        }

        if (_thumbResizer != null)
        {
            _thumbResizer.SetNumSteps(viewportInt, contentInt);
        }
    }

    public void SetValue(float normalizedValue)
    {
        float clamped = Mathf.Clamp01(normalizedValue);
        _lastNotifiedValue = clamped;

        if (_slider == null || Mathf.Approximately(_slider.value, clamped))
        {
            return;
        }

        _suppressEvents = true;
        _slider.value = clamped;
        _suppressEvents = false;
    }

    private void HandleChange()
    {
        if (_suppressEvents)
        {
            return;
        }

        float current = Value;
        if (!Mathf.Approximately(current, _lastNotifiedValue))
        {
            _lastNotifiedValue = current;
            OnValueChanged?.Invoke(current);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            OnValueChanged = null;
            OnStepRequested = null;

            for (int i = 0; i < _stepButtons.Count; i++)
            {
                if (_stepButtons[i] != null && _stepButtons[i].onClick != null)
                {
                    _stepButtons[i].onClick.Clear();
                }
            }
            _stepButtons.Clear();

            if (_slider != null && _slider.onChange != null)
            {
                _slider.onChange.Clear();
            }
        }

        base.Dispose(disposing);
    }
}
