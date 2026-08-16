using UnityEngine;
using System.Collections.Generic;

public class ProceduralAssetGenerator : MonoBehaviour
{
    private static Dictionary<string, Sprite> _spriteCache = new Dictionary<string, Sprite>();

    private static Color[] itemTypeColors = new Color[]
    {
        new Color(0.8f, 0.6f, 0.2f, 1f),    // Nature - golden yellow
        new Color(0.6f, 0.2f, 0.8f, 1f),    // Magic - purple
        new Color(0.4f, 0.8f, 0.9f, 1f),    // Gems - cyan
        new Color(0.9f, 0.4f, 0.6f, 1f),    // Creatures - pink/red
        new Color(0.7f, 0.5f, 0.3f, 1f),    // Buildings - brown
        new Color(0.9f, 0.7f, 0.2f, 1f)     // Food - orange
    };

    private static Color[] rarityColors = new Color[]
    {
        new Color(0.6f, 0.6f, 0.6f, 1f),    // Common - gray
        new Color(0.2f, 0.6f, 0.9f, 1f),    // Rare - blue
        new Color(0.7f, 0.2f, 0.9f, 1f),    // Epic - purple
        new Color(1f, 0.84f, 0f, 1f)        // Legendary - gold
    };

    public enum ItemType { Nature = 0, Magic = 1, Gems = 2, Creatures = 3, Buildings = 4, Food = 5 }
    public enum Rarity { Common = 0, Rare = 1, Epic = 2, Legendary = 3 }

    public static Sprite GenerateItemSprite(ItemType itemType, int tier, Rarity rarity = Rarity.Common)
    {
        string cacheKey = $"{itemType}_{tier}_{rarity}";

        if (_spriteCache.ContainsKey(cacheKey))
        {
            return _spriteCache[cacheKey];
        }

        Sprite generatedSprite = null;

        switch (tier)
        {
            case 1:
                generatedSprite = GenerateTier1Sprite(itemType, rarity);
                break;
            case 2:
                generatedSprite = GenerateTier2Sprite(itemType, rarity);
                break;
            case 3:
                generatedSprite = GenerateTier3Sprite(itemType, rarity);
                break;
            case 4:
                generatedSprite = GenerateTier4Sprite(itemType, rarity);
                break;
            case 5:
                generatedSprite = GenerateTier5Sprite(itemType, rarity);
                break;
            case 6:
                generatedSprite = GenerateTier6Sprite(itemType, rarity);
                break;
            default:
                generatedSprite = GenerateTier1Sprite(itemType, rarity);
                break;
        }

        CacheGeneratedSprite(cacheKey, generatedSprite);
        return generatedSprite;
    }

    private static Sprite GenerateTier1Sprite(ItemType itemType, Rarity rarity)
    {
        int size = 32;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.name = $"Tier1_{itemType}_{rarity}";

        Color baseColor = GetRarityColor(rarity);
        Color centerColor = Color.white;

        DrawCircleGradient(texture, size / 2, size / 2, size / 2 - 2, centerColor, baseColor);
        texture.Apply();

        return CreateSpriteFromTexture(texture, size);
    }

    private static Sprite GenerateTier2Sprite(ItemType itemType, Rarity rarity)
    {
        int size = 48;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.name = $"Tier2_{itemType}_{rarity}";

        Color baseColor = GetItemTypeColor(itemType);
        Color rarityColor = GetRarityColor(rarity);
        Color blendedColor = Color.Lerp(baseColor, rarityColor, 0.4f);
        Color centerColor = Color.white * 0.9f;

        DrawCircleGradient(texture, size / 2, size / 2, size / 2 - 2, centerColor, blendedColor);
        texture.Apply();

        return CreateSpriteFromTexture(texture, size);
    }

    private static Sprite GenerateTier3Sprite(ItemType itemType, Rarity rarity)
    {
        int size = 48;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.name = $"Tier3_{itemType}_{rarity}";

        Color baseColor = GetItemTypeColor(itemType);
        Color accentColor = GetRarityColor(rarity);
        Color centerColor = Color.white * 0.95f;

        DrawCircleGradient(texture, size / 2, size / 2, size / 2 - 2, centerColor, baseColor);
        DrawRingIndicator(texture, size / 2, size / 2, size / 2 - 8, 2, accentColor);
        texture.Apply();

        return CreateSpriteFromTexture(texture, size);
    }

    private static Sprite GenerateTier4Sprite(ItemType itemType, Rarity rarity)
    {
        int size = 64;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.name = $"Tier4_{itemType}_{rarity}";

        Color baseColor = GetItemTypeColor(itemType);
        Color rarityColor = GetRarityColor(rarity);
        Color blendedColor = Color.Lerp(baseColor, rarityColor, 0.5f);
        Color centerColor = Color.white;

        DrawCircleGradient(texture, size / 2, size / 2, size / 2 - 2, centerColor, blendedColor);
        DrawRingIndicator(texture, size / 2, size / 2, size / 2 - 10, 2, rarityColor);
        DrawRingIndicator(texture, size / 2, size / 2, size / 2 - 16, 2, rarityColor);
        DrawGlowEffect(texture, size / 2, size / 2, size / 2 - 2, 0.3f);
        texture.Apply();

        return CreateSpriteFromTexture(texture, size);
    }

    private static Sprite GenerateTier5Sprite(ItemType itemType, Rarity rarity)
    {
        int size = 64;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.name = $"Tier5_{itemType}_{rarity}";

        Color baseColor = GetItemTypeColor(itemType);
        Color rarityColor = GetRarityColor(rarity);
        Color centerColor = Color.white;

        DrawCircleGradient(texture, size / 2, size / 2, size / 2 - 2, centerColor, baseColor);
        DrawRingIndicator(texture, size / 2, size / 2, size / 2 - 10, 2, rarityColor);
        DrawRingIndicator(texture, size / 2, size / 2, size / 2 - 16, 2, rarityColor);
        DrawRingIndicator(texture, size / 2, size / 2, size / 2 - 22, 2, rarityColor);
        DrawGlowEffect(texture, size / 2, size / 2, size / 2 - 2, 0.5f);
        texture.Apply();

        return CreateSpriteFromTexture(texture, size);
    }

    private static Sprite GenerateTier6Sprite(ItemType itemType, Rarity rarity)
    {
        int size = 96;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.name = $"Tier6_{itemType}_{rarity}";

        Color centerColor = Color.white;
        int centerX = size / 2;
        int centerY = size / 2;
        int radius = size / 2 - 2;

        DrawRainbowGradientCircle(texture, centerX, centerY, radius);
        DrawSixStarIndicators(texture, centerX, centerY, radius - 16);
        DrawGlowEffect(texture, centerX, centerY, radius, 0.7f);
        texture.Apply();

        return CreateSpriteFromTexture(texture, size);
    }

    private static void DrawCircleGradient(Texture2D texture, int centerX, int centerY, int radius, Color centerColor, Color edgeColor)
    {
        int size = texture.width;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - centerX;
                float dy = y - centerY;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);

                if (distance <= radius)
                {
                    float t = distance / radius;
                    Color pixelColor = Color.Lerp(centerColor, edgeColor, t * t);
                    texture.SetPixel(x, y, pixelColor);
                }
                else
                {
                    texture.SetPixel(x, y, new Color(0, 0, 0, 0));
                }
            }
        }
    }

    private static void DrawRainbowGradientCircle(Texture2D texture, int centerX, int centerY, int radius)
    {
        int size = texture.width;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - centerX;
                float dy = y - centerY;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);
                float angle = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg + 180f;

                if (distance <= radius)
                {
                    float hue = angle / 360f;
                    float saturation = distance / radius;
                    saturation = Mathf.Clamp01(saturation);
                    Color rainbowColor = Color.HSVToRGB(hue, saturation, 1f);
                    rainbowColor.a = 1f;
                    texture.SetPixel(x, y, rainbowColor);
                }
                else
                {
                    texture.SetPixel(x, y, new Color(0, 0, 0, 0));
                }
            }
        }
    }

    private static void DrawRingIndicator(Texture2D texture, int centerX, int centerY, int ringRadius, int thickness, Color ringColor)
    {
        int size = texture.width;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - centerX;
                float dy = y - centerY;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);

                if (Mathf.Abs(distance - ringRadius) <= thickness)
                {
                    Color currentColor = texture.GetPixel(x, y);
                    Color blended = Color.Lerp(currentColor, ringColor, 0.7f);
                    texture.SetPixel(x, y, blended);
                }
            }
        }
    }

    private static void DrawSixStarIndicators(Texture2D texture, int centerX, int centerY, int orbitRadius)
    {
        int starRadius = 4;

        for (int i = 0; i < 6; i++)
        {
            float angle = (i / 6f) * Mathf.PI * 2f;
            int starX = centerX + (int)(Mathf.Cos(angle) * orbitRadius);
            int starY = centerY + (int)(Mathf.Sin(angle) * orbitRadius);

            DrawStar(texture, starX, starY, starRadius);
        }
    }

    private static void DrawStar(Texture2D texture, int centerX, int centerY, int size)
    {
        int textureSize = texture.width;
        Color starColor = new Color(1f, 0.84f, 0f, 1f);

        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                float dx = x - centerX;
                float dy = y - centerY;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);

                if (distance <= size)
                {
                    Color currentColor = texture.GetPixel(x, y);
                    Color blended = Color.Lerp(currentColor, starColor, 0.8f);
                    texture.SetPixel(x, y, blended);
                }
            }
        }
    }

    private static void DrawGlowEffect(Texture2D texture, int centerX, int centerY, int radius, float intensity)
    {
        int size = texture.width;
        int glowRange = Mathf.RoundToInt(radius * 1.2f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - centerX;
                float dy = y - centerY;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);

                if (distance > radius && distance <= glowRange)
                {
                    float glowFalloff = (distance - radius) / (glowRange - radius);
                    glowFalloff = 1f - glowFalloff;

                    Color currentColor = texture.GetPixel(x, y);
                    Color glowColor = new Color(1f, 1f, 1f, glowFalloff * intensity);
                    Color blended = Color.Lerp(currentColor, currentColor + glowColor, glowFalloff * 0.3f);
                    texture.SetPixel(x, y, blended);
                }
            }
        }
    }

    private static Color GetItemTypeColor(ItemType itemType)
    {
        return itemTypeColors[(int)itemType];
    }

    private static Color GetRarityColor(Rarity rarity)
    {
        return rarityColors[(int)rarity];
    }

    private static Sprite CreateSpriteFromTexture(Texture2D texture, int size)
    {
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;

        Sprite sprite = Sprite.Create(
            texture,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            100f
        );

        sprite.name = texture.name;
        return sprite;
    }

    public static void CacheGeneratedSprite(string spriteId, Sprite sprite)
    {
        if (!_spriteCache.ContainsKey(spriteId))
        {
            _spriteCache[spriteId] = sprite;
        }
    }

    public static Sprite GetCachedSprite(string spriteId)
    {
        if (_spriteCache.ContainsKey(spriteId))
        {
            return _spriteCache[spriteId];
        }
        return null;
    }

    public static void ClearSpriteCache()
    {
        foreach (var sprite in _spriteCache.Values)
        {
            if (sprite != null && sprite.texture != null)
            {
                Object.Destroy(sprite.texture);
            }
            Object.Destroy(sprite);
        }
        _spriteCache.Clear();
    }

    public static Dictionary<string, Sprite> GetAllCachedSprites()
    {
        return new Dictionary<string, Sprite>(_spriteCache);
    }
}
