using Core.ECS;
using Editor.Selection;
using Core.Math;
using Core.GameData;
using Core.Physics.Components;
<<<<<<< HEAD
using Runtime;
using System.Linq;
=======
using System.Net.Mail;
using Core.HierarchyComponents;
>>>>>>> 6ec7855

// логика редактора - что можно делать со сценой
// панели вызывают эти методы, не трогая World
namespace Editor.Model;
public sealed class EditorActions
{
    private readonly EditorDocument _document;
    private readonly SelectionService _selection;
    private readonly EditorServices _services;
    private readonly EditorStatus _status;
    public EditorActions(
        EditorDocument document,
        SelectionService selection,
        EditorServices services,
        EditorStatus status)
    {
        _document = document;
        _selection = selection;
        _services = services;
        _status = status;
    }

    public ActionResult CreateEntity(string name)
    {
        name = name.Trim();

        if (name.Length == 0)
        {
            return ActionResult.Fail("Name can't be empty");
        }
        var scene = _document.Scene;
        var entity = scene.World.CreateEntity();

        scene.World.AddComponent(entity, new Transform());
        scene.World.AddComponent(entity, new NameComponent(name));
        scene.World.AddComponent(entity, new RootEntity());

        _selection.Select(entity);
        _document.MarkDirty();
        return ActionResult.Ok();
    }

    public ActionResult MakeRoot(Entity entity)
    {
        var world = _document.Scene.World;

        if (world.HasComponent<RootEntity>(entity)) return ActionResult.Fail("Entity is already root"); 

        var parentComponent = world.GetComponent<Parent>(entity);
        var parent = parentComponent.GetParent();

        var folderComponent = world.GetComponent<Folder>(parent);
        folderComponent.RemoveChild(entity);

        world.RemoveComponent<Parent>(entity);
        world.AddComponent(entity, new RootEntity());
        return ActionResult.Ok();

    }
    //перемещаем в папку (удаляем у старого родителя, добавляем новому
    public ActionResult MoveToFolder(Entity folder, Entity entity)
    {
        if (IsRelatives(folder, entity)) return ActionResult.Fail("Objects are relatives");

        var world = _document.Scene.World;
        var folderComponent = world.GetComponent<Folder>(folder);

        //если наша сущность была корневой, то надо удалить компонент
        if (world.HasComponent<RootEntity>(entity))
        {
            world.RemoveComponent<RootEntity>(entity);
            world.AddComponent(entity, new Parent(folder));

        } //если сущность не корневая, то у нее обязан быть родитель
        else if (world.HasComponent<Parent>(entity))
        {
            ref var parentComponent = ref world.GetComponent<Parent>(entity);
            //переназначаем родителя
            var oldParent = parentComponent.GetParent();
            parentComponent.SetParent(folder);

            //старый родитель - папка, удаляем из нее
            if (world.HasComponent<Folder>(oldParent))
            {

                var oldFolderComponent = world.GetComponent<Folder>(oldParent);
                //удаляем у старого родителя ребенка
                oldFolderComponent.RemoveChild(entity);
            }

        }

        folderComponent.AddChild(entity);
        return ActionResult.Ok();

    }
    public ActionResult CreateFolder(string name)
    {
        name = name.Trim();

        if (name.Length == 0)
        {
            return ActionResult.Fail("Name can't be empty");
        }
        var scene = _document.Scene;
        var entity = scene.World.CreateEntity();

        scene.World.AddComponent(entity, new Transform());
        scene.World.AddComponent(entity, new NameComponent(name));
        scene.World.AddComponent(entity, new RootEntity());
        scene.World.AddComponent(entity, new Folder());

        _selection.Select(entity);
        _document.MarkDirty();
        return ActionResult.Ok();
    }

    public string GetEntityName(Entity entity)
    {
        var world = _document.Scene.World;
        if (world.HasComponent<NameComponent>(entity))
        {
            var compName = world.GetComponent<NameComponent>(entity);
            return compName.Name;
        }
        return "Entity " + entity.Id;
    }

    public bool HasEntityName(string name)
    {
        var names = _document.Scene.World.GetPool<NameComponent>();

        foreach (var compName in names.Values)
        {
            if (compName.Name == name)
            {
                return true;
            } 
        }
        return false;
    }

    public ActionResult DeleteEntity(Entity entity)
    {
        var world = _document.Scene.World;

        if (!world.IsAlive(entity))
        {
            return ActionResult.Fail("The entity was not found");
        }

        world.DestroyEntity(entity);
        
        if (_selection.IsSelected(entity))
        {
            _selection.Clear();
        }

        _document.MarkDirty();
        return ActionResult.Ok();
    }

    public ActionResult DeleteFolder(Entity entity)
    {
        var world = _document.Scene.World;

        if (!world.IsAlive(entity))
        {
            return ActionResult.Fail("The folder was not found");
        }
        if(!world.HasComponent<Folder>(entity))
        {
            return ActionResult.Fail("Object was not folder");
        }
        ref var folderComponent = ref world.GetComponent<Folder>(entity);

        foreach (var child in folderComponent.GetChildren())
        {
            if (world.HasComponent<Folder>(child)) DeleteFolder(child);
            else DeleteEntity(child);
        }
        world.DestroyEntity(entity);

        if (_selection.IsSelected(entity))
        {
            _selection.Clear();
        }

        _document.MarkDirty();
        return ActionResult.Ok();
    }

    public ActionResult SetPosition(Entity entity, float x, float y)
    {
        var world = _document.Scene.World;

        if (!world.IsAlive(entity))
        {
            return ActionResult.Fail("The entity was not found");
        }
        if (!world.HasComponent<Transform>(entity))
        {
            return ActionResult.Fail("The entity has not Position");
        }

        ref var pos = ref world.GetComponent<Transform>(entity);
        pos.Position = new Vector2(x, y);

        _document.MarkDirty();
        return ActionResult.Ok();
    }

<<<<<<< HEAD
    public void SelectEntity(EditorContext context, int localX, int localY)
    {   
        var xnaVector = new Microsoft.Xna.Framework.Vector2(localX, localY);
        var worldPos = context.ViewPort.Camera.ScreenToWorld(xnaVector);
        _status.Success($"World pos: {worldPos.X:F1}, {worldPos.Y:F1}");

        var wrld = _document.Scene.World;

        var sprites = wrld.GetPool<Sprite>()
            .OrderByDescending(k => k.Value.Layer) // сортировка от большего к меньшему слою
            .ThenByDescending(k => k.Key); // если слои совпадают

        foreach (var k in sprites)
        {
            var entity = new Entity(k.Key);

            if (!wrld.HasComponent<Transform>(entity))
            {
                continue;
            }
            var sprite = k.Value;
            var transform = wrld.GetComponent<Transform>(entity);

            float width, height;

            var rect = Culling.CalculateAABB(context.ResourceManager, sprite, transform);

            if (!rect.HasValue) return;
            
            width = rect.Value.Width;
            height = rect.Value.Height;


            var realRect = rect.Value;
            // Position - левый верхний угол
            float left = realRect.X;
            float right = realRect.X + width;
            float top = realRect.Y;
            float bottom = realRect.Y + height;

            if (worldPos.X >= left && worldPos.X <= right && worldPos.Y >= top && worldPos.Y <= bottom)
            {
                _selection.Select(entity);
                return;
            }
        }
        _selection.Clear();
=======
    //проверка что у родителя ребенок не является предком
    private bool IsRelatives(Entity parent, Entity child)
    {
        var world = _document.Scene.World;
        //если родитель корневой, то точно ложь
        if (world.HasComponent<RootEntity>(parent)) return false;

        var ancestor = world.GetComponent<Parent>(parent).GetParent();

        //идем по предкам родитяля, пока не дойдем до корня
        while (!world.HasComponent<RootEntity>(ancestor))
        {
            if (ancestor == child) return true;
            //переход к некст предку
            ancestor = world.GetComponent<Parent>(ancestor).GetParent();
        }
        //проверка корня
        if (ancestor == child) return true;
        return false;
>>>>>>> 6ec7855
    }
}