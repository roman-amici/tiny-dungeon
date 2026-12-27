using TinyEngine.General;

public class TileMap<T> : Map2D<T> where T : struct
{
    public TileMap(
        uint width,
        uint height,
        Vector2D worldSpaceStride) : base(width, height)
    {
        WorldSpaceStride = worldSpaceStride;
    }

    public Vector2D WorldSpaceStride { get; }

    public (T? tile, Rect2D rect) FromWorldCoords(double x, double y)
    {
        var tx = Math.Floor(x / WorldSpaceStride.X);
        var ty = Math.Floor(y / WorldSpaceStride.Y);

        var tile = SafeGet((int)tx, (int)ty);

        var topLeft = new Point2D(tx * WorldSpaceStride.X, ty * WorldSpaceStride.Y);
        var rect = new Rect2D(topLeft, WorldSpaceStride.X, WorldSpaceStride.Y);

        return (tile, rect);
    }
}