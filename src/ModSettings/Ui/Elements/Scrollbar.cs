using MelonLoader;
using UnityEngine;

using ModSettings.Ui.Styles;

namespace ModSettings.Ui.Elements;

internal sealed class Scrollbar : Element
{
    // TODO: Consider routing through a single shared mod logger.
    private static readonly MelonLogger.Instance Logger = new($"ModSettings.{nameof(Scrollbar)}");

    private readonly Il2Cpp.UISlider _slider;
    private readonly Il2Cpp.ScrollbarThumbResizer? _thumbResizer;
    private readonly List<Il2Cpp.UIButton> _stepButtons = [];

    private float _lastNotifiedPosition;
    private bool _suppressEvents;

    public event Action<float>? OnPositionChanged;
    public event Action<int>? OnStepRequested;

    private Scrollbar(
        GameObject root,
        GameObject spawned,
        Il2Cpp.UISlider slider,
        Il2Cpp.ScrollbarThumbResizer? thumbResizer,
        int height
    ) : base(root)
    {
        _slider = slider;
        _thumbResizer = thumbResizer;

        float originalHeight = _slider.backgroundWidget != null
            ? _slider.backgroundWidget.height
            : height;

        ResizeTrackWidget(_slider.backgroundWidget, height);
        ResizeTrackWidget(_slider.foregroundWidget, height);
        ConfigureStepButtons(spawned, (height - originalHeight) * 0.5f);

        Il2Cpp.EventDelegate.Set(_slider.onChange, new Action(HandleChange));
        SetPosition(0f);
        SetActive(false);
    }

    public static Scrollbar? TryCreate(
        GameObject parent,
        ScrollbarStyle style,
        int height,
        int? layer = null
    )
    {
        ArgumentNullException.ThrowIfNull(style);

        if (height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height), "Height must be positive.");
        }

        if (style.Prefab == null)
        {
            Logger.Warning("ScrollbarStyle.Prefab is null.");
            return null;
        }

        GameObject root = CreateChild(parent, "Scrollbar", layer);
        GameObject spawned = Il2Cpp.NGUITools.AddChild(root, style.Prefab);
        SetLayerRecursive(spawned, root.layer);

        Il2Cpp.UISlider? slider = spawned.GetComponentInChildren<Il2Cpp.UISlider>(true);
        if (slider == null)
        {
            Logger.Warning("UISlider component is missing on Scrollbar prefab.");
            Il2Cpp.NGUITools.Destroy(root);
            return null;
        }

        Il2Cpp.ScrollbarThumbResizer? thumbResizer =
            spawned.GetComponentInChildren<Il2Cpp.ScrollbarThumbResizer>(true);

        return new Scrollbar(
            root,
            spawned,
            slider,
            thumbResizer,
            height
        );
    }

    public void SetRange(float viewportSize, float contentSize)
    {
        if (IsDisposed)
        {
            return;
        }

        int viewportInt = Mathf.RoundToInt(viewportSize);
        int contentInt = Mathf.CeilToInt(contentSize);
        bool needsScroll = viewportInt > 0 && contentInt > viewportInt;

        SetActive(needsScroll);

        if (needsScroll && _thumbResizer != null)
        {
            _thumbResizer.SetNumSteps(viewportInt, contentInt);
        }
    }

    public void SetPosition(float normalizedPosition)
    {
        if (IsDisposed || _slider == null)
        {
            return;
        }

        float clamped = Mathf.Clamp01(normalizedPosition);
        _lastNotifiedPosition = clamped;

        if (Mathf.Approximately(_slider.value, clamped))
        {
            return;
        }

        _suppressEvents = true;
        try
        {
            _slider.value = clamped;
        }
        finally
        {
            _suppressEvents = false;
        }
    }

    protected override void OnDispose()
    {
        OnPositionChanged = null;
        OnStepRequested = null;

        for (int i = 0; i < _stepButtons.Count; i++)
        {
            Il2Cpp.UIButton btn = _stepButtons[i];
            if (btn != null && btn.onClick != null)
            {
                btn.onClick.Clear();
            }
        }

        _stepButtons.Clear();

        if (_slider != null && _slider.onChange != null)
        {
            _slider.onChange.Clear();
        }
    }

    private void HandleChange()
    {
        if (_suppressEvents || IsDisposed || _slider == null)
        {
            return;
        }

        float current = Mathf.Clamp01(_slider.value);
        if (!Mathf.Approximately(current, _lastNotifiedPosition))
        {
            _lastNotifiedPosition = current;
            OnPositionChanged?.Invoke(current);
        }
    }

    private void RequestStep(int direction)
    {
        if (!IsDisposed)
        {
            OnStepRequested?.Invoke(direction);
        }
    }

    private void ConfigureStepButtons(GameObject spawned, float halfHeightDelta)
    {
        var buttons = spawned.GetComponentsInChildren<Il2Cpp.UIButton>(true);
        Transform sliderTransform = _slider.transform;

        for (int i = 0; i < buttons.Length; i++)
        {
            Il2Cpp.UIButton btn = buttons[i];
            if (btn.transform.IsChildOf(sliderTransform))
            {
                continue;
            }

            Vector3 pos = btn.transform.localPosition;
            if (pos.y > 0f)
            {
                ConfigureStepButton(btn, pos.y + halfHeightDelta, -1);
            }
            else if (pos.y < 0f)
            {
                ConfigureStepButton(btn, pos.y - halfHeightDelta, +1);
            }
        }
    }

    private void ConfigureStepButton(Il2Cpp.UIButton button, float newY, int direction)
    {
        Vector3 pos = button.transform.localPosition;
        button.transform.localPosition = new Vector3(pos.x, newY, pos.z);
        Il2Cpp.EventDelegate.Set(button.onClick, new Action(() => RequestStep(direction)));
        _stepButtons.Add(button);
    }

    private static void ResizeTrackWidget(Il2Cpp.UIWidget? widget, int height)
    {
        if (widget == null)
        {
            return;
        }

        widget.height = height;
        Il2Cpp.NGUITools.UpdateWidgetCollider(widget.gameObject);
    }
}
