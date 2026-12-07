using UnityEngine;

using ModSettings.Ui.Styles;

namespace ModSettings.Ui.Elements;

internal sealed class Background : Element
{
    private readonly List<Il2Cpp.UISprite> _anchoredSprites = [];

    public Background(
        GameObject parent,
        GameObject anchorTarget,
        BackgroundStyle style,
        int? layer = null
    ) : base(parent, "Background", layer)
    {
        ArgumentNullException.ThrowIfNull(style);

        if (anchorTarget == null)
        {
            throw new ArgumentNullException(nameof(anchorTarget));
        }

        CreateBackground(anchorTarget, style);
    }

    public void Refresh()
    {
        for (int i = 0; i < _anchoredSprites.Count; i++)
        {
            Il2Cpp.UISprite sprite = _anchoredSprites[i];
            if (sprite != null && sprite.isAnchored)
            {
                sprite.ResetAndUpdateAnchors();
            }
        }
    }

    protected override void OnDispose()
    {
        _anchoredSprites.Clear();
    }

    private void CreateBackground(
        GameObject anchorTarget,
        BackgroundStyle style
    )
    {
        for (int i = 0; i < style.Layers.Count; i++)
        {
            BackgroundLayer layerSpec = style.Layers[i];
            GameObject layer = CreateChild($"Layer_{i}");

            Il2Cpp.UISprite sprite = layer.AddComponent<Il2Cpp.UISprite>();

            layerSpec.Sprite.ApplyTo(sprite);
            layer.transform.localScale = layerSpec.LocalScale;
            layerSpec.Placement.ApplyTo(sprite, anchorTarget.transform);

            if (sprite.isAnchored)
            {
                _anchoredSprites.Add(sprite);
            }
        }
    }
}
