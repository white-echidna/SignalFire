using UnityEngine;

using ModSettings.Ui.Styles;

namespace ModSettings.Ui.Elements;

internal sealed class Background : Element
{
    private readonly List<Il2Cpp.UISprite> _sprites = [];

    public Background(
        GameObject parent,
        GameObject anchorTarget,
        BackgroundStyle style,
        int layer
    ) : base(parent, "Background", layer)
    {
        for (int i = 0; i < style.Layers.Count; i++)
        {
            BackgroundLayer layerSpec = style.Layers[i];
            GameObject layerObj = CreateChild(Root, $"Layer_{i}", layer);
            Il2Cpp.UISprite sprite = layerObj.AddComponent<Il2Cpp.UISprite>();

            layerSpec.Sprite.ApplyTo(sprite);
            layerObj.transform.localScale = layerSpec.LocalScale;

            switch (layerSpec.Placement)
            {
                case LayerPlacement.Fullscreen fullscreen:
                    AnchorFill(sprite, anchorTarget, fullscreen.Bleed);
                    break;

                case LayerPlacement.Anchored anchored:
                    anchored.Anchors.ApplyTo(sprite, anchorTarget.transform);
                    break;

                case LayerPlacement.Direct direct:
                    layerObj.transform.localPosition = direct.LocalPosition;
                    break;
            }

            _sprites.Add(sprite);
        }
    }

    public void Refresh()
    {
        for (int i = 0; i < _sprites.Count; i++)
        {
            if (_sprites[i] != null && _sprites[i].isAnchored)
            {
                _sprites[i].ResetAndUpdateAnchors();
            }
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _sprites.Clear();
        }
        base.Dispose(disposing);
    }
}
