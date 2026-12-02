using Microsoft.Xna.Framework;        
using Microsoft.Xna.Framework.Graphics;
using Render.Assets;
using Render.Graphics;

namespace Render.Text;

//перечисление для выбора выравнивания текста: по левому краю, по центру или по правому краю
public enum TextAlignment { Left, Center, Right }

public class TextRenderer
{
    //вызывает методы отрисовки, но не открывает и не закрывает батч сам
    private readonly Renderer _renderer;
    
    //хранилище ассетов: нужно, чтобы доставать шрифты по строковому пути, если они не переданы явно
    private readonly AssetCache _assetCache;

    //конструктор принимает готовые инструменты
    public TextRenderer(Renderer renderer, AssetCache assetCache)
    {
        _renderer = renderer;
        _assetCache = assetCache;
    }

    //измеряет, сколько пикселей в ширину и высоту займет данная строка при использовании этого шрифта
    public Vector2 Measure(string text, SpriteFont font)
    {
        Vector2 size = font.MeasureString(text ?? string.Empty);
        return new Vector2(size.X, size.Y);
    }

    //главный метод отрисовки: принимает текст, желаемую точку, цвет, шрифт и тип выравнивания
    public void Draw(string text, Vector2 position, Color color, SpriteFont font, TextAlignment alignment = TextAlignment.Left)
    {
        var size = Measure(text, font);
        
        float x = alignment switch
        {
            TextAlignment.Left => position.X,
            
            TextAlignment.Center => position.X - (size.X / 2f),
            
            TextAlignment.Right => position.X - size.X,
            
            _ => position.X
        };

        _renderer.DrawString(font, text, new Vector2(x, position.Y), color);
    }
}
