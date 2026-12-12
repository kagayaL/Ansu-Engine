using Render.Camera;
using Editor.Model;
using ImGuiNET;
using Microsoft.Xna.Framework;

namespace Editor.Tools;

public sealed class CameraController
{
    private Vector2? _previousWorld;
    private const float MinZoom = 0.25f;
    private const float MaxZoom = 4f;
    private const float ZoomFactor = 1.1f;
    // метод вызывается каждый кадр
    public void Update(EditorContext context)
    {
        var viewport = context.ViewPort;
        if (viewport.Camera == null || !viewport.IsMouseInside)
        {
            _previousWorld = null;
            return;
        } 
        Pan(viewport.Camera);
        Zoom(viewport.Camera);
    }

    // когда колесико зажимаем, должна камера перемещаться
    private void Pan(Camera2d camera)
    {
        bool isDragging = ImGui.IsMouseDragging(ImGuiMouseButton.Middle) || ImGui.IsMouseDragging(ImGuiMouseButton.Right);
        if (!isDragging)
        {
            _previousWorld = null;
            return;
        }

        var mouse = ImGui.GetMousePos(); // GetMousePos использует Vector2 из Numerics, а мы везде пользуемся из Microsoft.Xna.Framework
        Vector2 mousePos = new Vector2(mouse.X, mouse.Y);

        Vector2 cur = camera.ScreenToWorld(mousePos); // переводим экранные координаты мышки в координаты мира

        if (_previousWorld == null)
        {
            _previousWorld = cur;
            return;
        }

        Vector2 offset = cur - _previousWorld.Value;

        float newX = camera.Position.X - offset.X;
        float newY = camera.Position.Y - offset.Y;

        camera.Position = new Vector2(newX, newY);
        _previousWorld = camera.ScreenToWorld(mousePos); // обновляем мировые координаты
    }

    // когда вращаем - приближаем
    private void Zoom(Camera2d camera)
    {
        // 0 - колесико не прокручивалось
        // 1 || -1 - прокручивалось на 1 шаг вперед(+) или назад(-) + мб дробным
        float wheel = ImGui.GetIO().MouseWheel;
        if (wheel == 0f) return;

        var mouse = ImGui.GetMousePos(); 
        Vector2 mousePos = new Vector2(mouse.X, mouse.Y);
        Vector2 before = camera.ScreenToWorld(mousePos);

        float scalingFactor;

        if (wheel > 0f)
        {
            scalingFactor = ZoomFactor;
        } else
        {
            scalingFactor = 1f / ZoomFactor;
        }

        float newZoom = camera.Zoom * scalingFactor;
        camera.Zoom = Math.Clamp(newZoom, MinZoom, MaxZoom); // ограничиваем допустимый масштаб
        Vector2 after = camera.ScreenToWorld(mousePos);

        Vector2 offset = before - after;
        float newX = camera.Position.X + offset.X;
        float newY = camera.Position.Y + offset.Y;

        camera.Position = new Vector2(newX, newY);


        if (_previousWorld != null)
        {
            _previousWorld = camera.ScreenToWorld(mousePos);
        }
    }
}