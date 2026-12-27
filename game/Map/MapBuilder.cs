using TinyDungeon.Graphics;
using TinyEngine.Drawing;
using TinyEngine.Ecs;

namespace TinyDungeon.Map;

public class MapBuilder
{
    public static void BuildMap(
        World world,
        MapDefinition definition)
    {
        world.AddResource(new SpriteTileMap(definition.Width, definition.Height,
        new(16.0, 16.0), definition.Background)
        {
            DefaultKey = 0,
        });
    }
}

public class MapDefinition
{
    public required uint Height { get; init; }
    public required uint Width { get; init; }

    public required SpriteAtlas<int> Background { get; init; }
}