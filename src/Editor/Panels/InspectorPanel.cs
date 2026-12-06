using Core.Attributes;
using Core.ECS;
using Core.Physics.Components;
using Core.Scene.Serialization;
using Editor.Model;
using ImGuiNET;
using Microsoft.VisualBasic;
using System.Reflection;
using System.Xml.Serialization;

namespace Editor.Panels;

// Св-ва выбранной сущности
public sealed class InspectorPanel : IPanel
{
    private readonly ComponentDrawer _componentDrawer = new();
    public void Draw(EditorContext context)
    {
        var io = ImGui.GetIO(); // глобальный объект ImGui с информацией о состоянии
        float windowWidth  = io.DisplaySize.X;
        float windowHeight = io.DisplaySize.Y;

         ImGui.SetNextWindowPos(
            new System.Numerics.Vector2(windowWidth - Constants.InspectorWidth, Constants.ToolbarHeight),
            ImGuiCond.Always);
        ImGui.SetNextWindowSize(
            new System.Numerics.Vector2(Constants.InspectorWidth, windowHeight - Constants.StatusBarHeight),
            ImGuiCond.Always);

        var flags = Constants.PanelsFlags;
        
        ImGui.Begin("Inspector", flags);

        var selected = context.Selection.Selected;
        if (selected == null)
        {
            ImGui.TextUnformatted("Nothing has been chosen");
        }
        else
        {
            string name = context.Actions.GetEntityName(selected.Value);
            ImGui.Text($"Name: {name}");
            
            ImGui.Separator();

            var world = context.Document.Scene.World;
            if (world.HasComponent<Transform>(selected.Value)) {
                ref var transform = ref world.GetComponent<Transform>(selected.Value);

                _componentDrawer.DrawComponent(ref transform);

            }
            else
            {
                ImGui.TextUnformatted("No transform component");
            }
        }
        
        ImGui.End();
    }

    /*//возвращает список всех доступных для добавления компонентов для сущности.
    //Возвращает список ComponentInfo из name и type.
    private IEnumerable<ComponentInfo> GetAviable(EditorContext context, Entity entity)
    {
        var result = new List<ComponentInfo>();

        var components = context.ComponentRegister.GetTypes();
        var world = context.Document.Scene.World;

        foreach (var component in components)
        {
            Type type = component.type;
            var hiddenAtr = type.GetCustomAttribute<HiddenAttribute>();
            if (hiddenAtr != null) continue;

            if (!world.HasComponent(entity, type))
            {
                result.Add(component);
            }
        }

        return result;

    }*/
}