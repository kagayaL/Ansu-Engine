using Editor.Model;
using ImGuiNET;
using Microsoft.Xna.Framework;
using Core.ECS;
using Core.Physics.Components;

namespace Editor.Tools;

public sealed class EntityDragDrop
{
    private Entity? _draggedEntity;
    private Vector2 _offset;
    public void Update(EditorContext context)
    {
        var viewport = context.ViewPort;
        // сущность не выбрана - перетаскивать нечего
        if (!ImGui.IsMouseDown(ImGuiMouseButton.Left))
        {
            _draggedEntity = null;
            return;
        }

        if (!viewport.IsMouseInside || viewport.Camera == null)
        {
            _draggedEntity = null;
            return;
        }

        var world = context.Document.Scene.World;
        var MouseWorld = viewport.MouseWorldPosition;

        // начало перетаскивания
        if (ImGui.IsMouseClicked(ImGuiMouseButton.Left))
        {
            _draggedEntity = null;
            var mousePos = ImGui.GetMousePos();

            context.Actions.SelectEntity(context, (int)mousePos.X, (int)mousePos.Y);

            var selected = context.Selection.Selected;

            if(!selected.HasValue) return;
            var entity = selected.Value;
            // берем только сущностей с компонентом трансформ
            if (!world.IsAlive(entity) || !world.HasComponent<Transform>(entity)) return;
            var transform = world.GetComponent<Transform>(entity);
            _draggedEntity = entity;

            _offset = new Vector2(transform.Position.X - MouseWorld.X, transform.Position.Y - MouseWorld.Y);
            return;
        } 
        // если нечего перемещать
        if (!_draggedEntity.HasValue) return;
        var dragged = _draggedEntity.Value;
        // проверяем, можно ли продолжать перетаскивать сущность
        // например за время перемещения объект мб удален или потерять компонент трансформ
        if (!world.IsAlive(dragged) || !world.HasComponent<Transform>(dragged)
         || !context.Selection.IsSelected(dragged)){
            _draggedEntity = null;
            return;
        }

        if (ImGui.IsMouseDragging(ImGuiMouseButton.Left))
        {
            var newPos = MouseWorld + _offset;
            var transform = world.GetComponent<Transform>(dragged);
            // меняем только если что-то изменилось
            if (transform.Position.X != newPos.X || transform.Position.Y != newPos.Y)
            {
                context.Actions.SetPosition(dragged, newPos.X, newPos.Y);
            }
        }

    }
}