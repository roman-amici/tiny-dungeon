using TinyEngine.Drawing;
using TinyEngine.Ecs;
using TinyEngine.General;

namespace TinyDungeon.Graphics;

public class RenderTileMapSystem(
    SpriteTileMap tileMap,
    Screen screen,
    Camera camera) : GameSystem
{
    public override void Execute()
    {
        // Start on a tile boundary so partially visible tiles at every edge are drawn.
        var start = tileMap.FromWorldCoords(
            camera.WorldViewport.TopLeft.X,
            camera.WorldViewport.TopLeft.Y).rect.TopLeft;
        var end = camera.WorldViewport.BottomRight;

        for (var x = start.X; x < end.X; x += tileMap.WorldSpaceStride.X)
        {
            for (var y = start.Y; y < end.Y; y += tileMap.WorldSpaceStride.Y)
            {
                var (tile, rect) = tileMap.FromWorldCoords(x, y);
                tileMap.Atlas.DrawSprite(new Sprite<int>(tile ?? tileMap.DefaultKey)
                {
                    Transform = rect
                }, screen, camera);
            }
        }
    }
}

public class SpriteTileLayers
{
    public SpriteTileLayers(params SpriteTileMap[] layers)
    {
        Layers = layers;
    }

    public SpriteTileMap[] Layers { get; }
}

public class SpriteTileMap : TileMap<int>
{
    public SpriteTileMap(
        uint width,
        uint height,
        Vector2D worldSpaceStride,
        SpriteAtlas<int> atlas) : base(width, height, worldSpaceStride)
    {
        Atlas = atlas;
    }

    public int DefaultKey { get; init; }

    public SpriteAtlas<int> Atlas { get; }
}
