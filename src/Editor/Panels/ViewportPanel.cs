using ImGuiNET;
using Editor.Model;
using Microsoft.Xna.Framework;  
using Editor.Tools;
using System.Runtime.CompilerServices;
using System.Net.Http.Headers;

namespace Editor.Panels;
// центральная панель
public sealed class ViewportPanel : IPanel
{
    private readonly EntityDragDrop _dragController = new();
    private readonly CameraController _cameraController = new();

    public void Draw(EditorContext context)
    {
        var io = ImGui.GetIO(); // глобальный объект ImGui с информацией о состоянии
        float windowHeight = io.DisplaySize.Y;
        float windowWidth  = io.DisplaySize.X;

        var pos = new System.Numerics.Vector2(
        Constants.HierarchyWidth, 
        Constants.ToolbarHeight);
    
        var size = new System.Numerics.Vector2(
            windowWidth - Constants.HierarchyWidth - Constants.InspectorWidth,
            windowHeight - Constants.ToolbarHeight - Constants.StatusBarHeight);

        ImGui.SetNextWindowPos(pos, ImGuiCond.Always);
        ImGui.SetNextWindowSize(size, ImGuiCond.Always);
        
        var flags = Constants.PanelsFlags | ImGuiWindowFlags.NoBackground;

            ImGui.Begin("Viewport", flags);
            context.ViewPort.ScreenBounds = new Rectangle(
                (int)pos.X, (int)pos.Y,
                (int)size.X, (int)size.Y
            );

            context.ViewPort.IsMouseInside = ImGui.IsWindowHovered();
            _cameraController.Update(context);
            
            if (context.ViewPort.IsMouseInside && context.ViewPort.Camera != null)
            {
                var mousePos = ImGui.GetMousePos();

                var localMousePos = new Vector2(mousePos.X, mousePos.Y);

                context.ViewPort.MouseWorldPosition = context.ViewPort.Camera.ScreenToWorld(localMousePos);
            }
            _dragController.Update(context);
            ImGui.End();
    }
}