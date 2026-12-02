using Core.ECS;

namespace Core.GameData.TileMap;

public struct TileMapComponent : IComponent
{
    // Массив ID тайлов 
    public long[]? Grid { get; set; }
    // Высота сетки в клетках
    public int Rows { get; set; }
    // Ширина сетки в клетках
    public int Cols { get; set; }
    // Размер клетки в пикселях
    public int TileSize { get; set; }
    // Ссылка на TileSet
    public int TilesetsId { get; set; }
    //уровень отрисовки
    public int Layer { get; set; }

    public TileMapComponent(long[]? grid, int rows, int cols, int tileSize, int tilesetsId, int layer = 0)
    {
        Grid = grid;
        Rows = rows;
        Cols = cols;
        TileSize = tileSize;
        TilesetsId= tilesetsId;
        Layer = layer;
    }
}