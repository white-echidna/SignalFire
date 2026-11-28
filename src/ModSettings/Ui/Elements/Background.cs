using UnityEngine;

namespace ModSettings.Ui;

internal sealed class Background : Element
{
    public Background(GameObject parent, GameObject anchorTarget, BackgroundStyle style, int layer)
        : base(parent, "Background", layer)
    {
        for (int i = 0; i < style.Layers.Count; i++)
        {
            BackgroundLayer layerSpec = style.Layers[i];
            Il2Cpp.UISprite sprite = CreateChild(Root, $"Layer_{i}", layer).AddComponent<Il2Cpp.UISprite>();
            layerSpec.Sprite.ApplyTo(sprite);

            if (layerSpec.IsFullscreen)
            {
                AnchorFill(sprite, anchorTarget);
            }
            else
            {
                AnchorToCenter(sprite, anchorTarget, layerSpec.CenterOffset);
            }
        }
    }

    private static void AnchorToCenter(Il2Cpp.UIWidget widget, GameObject target, Vector2 offset)
    {
        float halfW = widget.width * 0.5f;
        float halfH = widget.height * 0.5f;

        widget.leftAnchor.target = target.transform;
        widget.leftAnchor.Set(0.5f, offset.x - halfW);
        widget.rightAnchor.target = target.transform;
        widget.rightAnchor.Set(0.5f, offset.x + halfW);

        widget.bottomAnchor.target = target.transform;
        widget.bottomAnchor.Set(0.5f, offset.y - halfH);
        widget.topAnchor.target = target.transform;
        widget.topAnchor.Set(0.5f, offset.y + halfH);

        widget.updateAnchors = Il2Cpp.UIRect.AnchorUpdate.OnEnable;
        widget.ResetAndUpdateAnchors();
    }
}
