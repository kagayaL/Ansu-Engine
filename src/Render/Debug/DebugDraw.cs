using Microsoft.Xna.Framework;
using Render.Graphics;

namespace Render.Debug;

//набор утилит для отрисовки отладочной геометрии (границы, точки, линии) поверх игрового мира
public class DebugDraw
{
    private readonly Renderer _renderer;

    public DebugDraw(Renderer renderer)
    {
        _renderer = renderer;
    }

    //рисует прямоугольник без заливки (контур) заданного цвета
    public void DrawWireRect(Rectangle rectangle, Color color, float thickness = 2f, float layerDepth = 0.99f)
    {
        Vector2 topLeft = new Vector2(rectangle.X, rectangle.Y);
        Vector2 topRight = new Vector2(rectangle.Right, rectangle.Y);
        Vector2 bottomLeft = new Vector2(rectangle.X, rectangle.Bottom);
        Vector2 bottomRight = new Vector2(rectangle.Right, rectangle.Bottom);

        _renderer.DrawLine(topLeft, topRight, color, thickness, layerDepth);
        _renderer.DrawLine(topRight, bottomRight, color, thickness, layerDepth);
        _renderer.DrawLine(bottomRight, bottomLeft, color, thickness, layerDepth);
        _renderer.DrawLine(bottomLeft, topLeft, color, thickness, layerDepth);
    }

    //рисует маленькую точку для визуализации конкретной координаты 
    public void DrawPoint(Vector2 position, Color color, float size = 8f, float layerDepth = 0.99f)
    {
        float halfSize = size / 2f;
        
        _renderer.DrawLine(
            new Vector2(position.X - halfSize, position.Y), 
            new Vector2(position.X + halfSize, position.Y), color, 2f, layerDepth);
            
        _renderer.DrawLine(
            new Vector2(position.X, position.Y - halfSize), 
            new Vector2(position.X, position.Y + halfSize), color, 2f, layerDepth);
    }

    //рисует простую линию между двумя точками
    public void DrawLine(Vector2 start, Vector2 end, Color color, float thickness = 2f, float layerDepth = 0.99f)
    {
        _renderer.DrawLine(start, end, color, thickness, layerDepth);
    }
}