using UnityEngine;

using ModSettings.Ui.Styles;
using ModSettings.Ui.Styles.Primitives;

namespace ModSettings.Ui.Elements;

internal sealed class Highlight : Element
{
    private readonly Il2Cpp.UISprite _sprite;
    private readonly TweenAlphaStyle _fade;

    private Il2Cpp.TweenAlpha? _tween;
    private bool _isHighlighted;

    private Highlight(
        GameObject parent,
        SpriteStyle spriteStyle,
        Vector3 offset,
        TweenAlphaStyle fade,
        int? layer
    ) : base(parent, "Highlight", layer)
    {
        _fade = fade;

        _sprite = Root.AddComponent<Il2Cpp.UISprite>();
        spriteStyle.ApplyTo(_sprite);
        _sprite.alpha = _fade.From;

        Root.transform.localPosition = offset;
        SetActive(false);
    }

    public static Highlight? TryCreate(
        GameObject parent,
        SpriteStyle? spriteStyle,
        Vector3 offset,
        TweenAlphaStyle fade,
        int? layer = null
    )
    {
        if (spriteStyle is null)
        {
            return null;
        }

        return new Highlight(parent, spriteStyle, offset, fade, layer);
    }

    public void SetHighlighted(bool highlighted, bool instant = false)
    {
        if (IsDisposed || Root == null || _sprite == null)
        {
            return;
        }

        if (!highlighted)
        {
            if (!_isHighlighted && !Root.activeSelf)
            {
                return;
            }

            _isHighlighted = false;
            StopTween();
            _sprite.alpha = _fade.From;
            SetActive(false);
            return;
        }

        if (_isHighlighted && !instant)
        {
            return;
        }

        _isHighlighted = true;
        SetActive(true);

        if (instant || _fade.Duration <= 0f)
        {
            StopTween();
            _sprite.alpha = _fade.To;
            return;
        }

        // Set starting alpha before Begin() because TweenAlpha uses current alpha as 'from'.
        _sprite.alpha = _fade.From;
        _tween = Il2Cpp.TweenAlpha.Begin(Root, _fade.Duration, _fade.To);

        if (_tween != null)
        {
            _tween.ignoreTimeScale = _fade.IgnoreTimeScale;
        }
    }

    protected override void OnDispose()
    {
        StopTween();
        _tween = null;
    }

    private void StopTween()
    {
        if (_tween != null)
        {
            _tween.enabled = false;
        }
    }
}
