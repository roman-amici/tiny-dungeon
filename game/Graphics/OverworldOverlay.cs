using TinyEngine.Drawing;
using TinyEngine.General;
using TinyEngine.SdlAbstractions;

namespace TinyDungeon.Graphics;

public enum OverworldSpriteKey
{
    Path,
    PathWithGrass1,
    PathWithGrass2,
    PathWithGrass3,
    PathWithGrass4,
    PathWithGrass5,
    PathWithGrass6,
    Grass,
    OvergrownGrass
}

public static class OverworldCoords
{
    public static List<(Rect2D, OverworldSpriteKey)> Green1 = [
        (new Rect2D(new(0,0), 16,16), OverworldSpriteKey.Path),
        (new Rect2D(new(16,0), 16,16), OverworldSpriteKey.PathWithGrass1),
        (new Rect2D(new(32,0), 16,16), OverworldSpriteKey.PathWithGrass2),
        (new Rect2D(new(48,0), 16,16), OverworldSpriteKey.PathWithGrass3),
        (new Rect2D(new(64,0), 16,16), OverworldSpriteKey.PathWithGrass4),
        (new Rect2D(new(80,0), 16,16), OverworldSpriteKey.PathWithGrass5),
        (new Rect2D(new(96,0), 16,16), OverworldSpriteKey.PathWithGrass6),
    ];
}


public class OverworldOverlay
{
    public static OverworldOverlay FromTexture(Texture spriteTexture)
    {
        var background = new SpriteAtlas<int>(spriteTexture);
        foreach (var (coord, key) in OverworldCoords.Green1)
        {
            background.AddSprite((int)key, coord);
        }

        return new OverworldOverlay()
        {
            Background = background
        };
    }

    public required SpriteAtlas<int> Background { get; set; }
}