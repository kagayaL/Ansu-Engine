using Core.Attributes;
using Core.ECS;
using Editor.Serialization;
using Editor.Model;
using ImGuiNET;
using System.Reflection;
using System.Numerics;

namespace Editor.Panels;

// Св-ва выбранной сущности
public sealed class InspectorPanel : IPanel
{
    private const string AddComponentPopupId = "AddComponentPopup";
    public void Draw(EditorContext context)
    {
        var io = ImGui.GetIO(); // глобальный объект ImGui с информацией о состоянии
        float windowWidth  = io.DisplaySize.X;
        float windowHeight = io.DisplaySize.Y;

         ImGui.SetNextWindowPos(
            new Vector2(windowWidth - Constants.InspectorWidth, Constants.ToolbarHeight),
            ImGuiCond.Always);
        ImGui.SetNextWindowSize(
            new Vector2(Constants.InspectorWidth, windowHeight - Constants.StatusBarHeight),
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
            Entity entity = selected.Value;

            string name = context.Actions.GetEntityName(entity);
            ImGui.Text($"Name: {name}");
            
            ImGui.Separator();

            var world = context.Document.Scene.World;

            var belongComponents = GetBelong(context, entity);
            //рисуем компоненты сущности
            foreach (var component in belongComponents)
            {
                ImGui.Button("X", new Vector2());
                component.Draw(world, entity);
                DrawDeleteComponentButton(context, entity, component);
                ImGui.Separator() ;
            }

            ImGui.Spacing();

            // кнопка добавления компонента на всю ширину панели
            float buttonWidth = ImGui.GetContentRegionAvail().X;
            if (ImGui.Button("Add Component", new Vector2(buttonWidth, 28f)))
            {
                ImGui.OpenPopup(AddComponentPopupId);
            }

            //русуем меню с доступными компонентами
            DrawAddComponentPopup(context, entity);

        }

        ImGui.End();    
    }

    private void DrawAddComponentPopup(EditorContext context, Entity entity)
    {
        var world = context.Document.Scene.World;
        if (!ImGui.BeginPopup(AddComponentPopupId))
            return;

        bool hasAny = false;

        foreach (var entry in GetAvailable(context, entity))
        {
            hasAny = true;

            // Получаем читаемое имя компонента из регистра (или используем entry.Type.Name)
            string label = context.ComponentRegister.TryGetName(entry, out var regName)
                ? regName!
                : entry.Type.Name;

            if (ImGui.MenuItem(label))
            {
                entry.AddComponent(world, entity);
                ImGui.CloseCurrentPopup();
            }
        }

        if (!hasAny)
        {
            ImGui.Text("No components available");
        }

        ImGui.EndPopup();
    }

    private void DrawDeleteComponentButton(EditorContext context, Entity entity, Entry component)
    {
        if (ImGui.Button("Delete"))
        {
            var world = context.Document.Scene.World;
            component.RemoveComponent(world, entity);
        }
    }
    
    // Возвращает компоненты, которых еще нет на сущности и у которых нет Hidden аттрибута
    private IEnumerable<Entry> GetAvailable(EditorContext context, Entity entity)
    {
        var world = context.Document.Scene.World;

        List<Entry> available = new List<Entry>();
        foreach (var entry in context.ComponentRegister.GetEntries())
        {
            if (entry.Type.GetCustomAttribute<HiddenAttribute>() != null)
                continue;

            if (!entry.Has(world, entity))
                available.Add(entry);
        }
        return available;
    }


    //Возвращает список компонентов принадлежащих сущности в виде Entry
    private IEnumerable<Entry> GetBelong(EditorContext context, Entity entity)
    {
        var result = new List<Entry>();

        var entiers = context.ComponentRegister.GetEntries();
        var world = context.Document.Scene.World;

        foreach (var entry in entiers)
        {
            Type type = entry.Type;

            if (entry.Has(world, entity))
            {
                result.Add(entry);
            }
        }

        return result;
    }
}