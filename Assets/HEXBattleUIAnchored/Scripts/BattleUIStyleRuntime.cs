using System.Collections.Generic;
using UnityEngine;

public static class BattleUIStyleRuntime
{
    private static readonly Dictionary<string, Sprite> SlicedCache = new Dictionary<string, Sprite>();
    private static readonly Dictionary<string, Sprite> SimpleCache = new Dictionary<string, Sprite>();

    public static Texture2D LoadTexture(string slot)
    {
        return Resources.Load<Texture2D>("BattleUI/Style/" + slot);
    }

    public static Sprite LoadSimpleSprite(string slot)
    {
        Sprite sprite;
        if (SimpleCache.TryGetValue(slot, out sprite) && sprite != null)
            return sprite;

        Texture2D tex = LoadTexture(slot);
        if (tex == null)
            return null;

        sprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
        SimpleCache[slot] = sprite;
        return sprite;
    }

    public static Sprite LoadSlicedSprite(string slot)
    {
        Sprite sprite;
        if (SlicedCache.TryGetValue(slot, out sprite) && sprite != null)
            return sprite;

        Texture2D tex = LoadTexture(slot);
        if (tex == null)
            return null;

        Vector4 border = GetBorder(slot, tex.width, tex.height);
        sprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect, border);
        SlicedCache[slot] = sprite;
        return sprite;
    }

    private static Vector4 GetBorder(string slot, int width, int height)
    {
        switch (slot)
        {
            case "panel_frame_left":
            case "panel_frame_right":
                return new Vector4(38f, 38f, 38f, 38f);
            case "bar_frame_main":
                return new Vector4(28f, 28f, 28f, 28f);
            case "bar_frame_small":
                return new Vector4(20f, 20f, 20f, 20f);
            case "hero_button_bg":
                return new Vector4(56f, 56f, 56f, 56f);
            case "hero_label_plate":
                return new Vector4(34f, 26f, 34f, 26f);
            default:
                return new Vector4(Mathf.Max(8f, width * 0.15f), Mathf.Max(8f, height * 0.15f), Mathf.Max(8f, width * 0.15f), Mathf.Max(8f, height * 0.15f));
        }
    }
}
