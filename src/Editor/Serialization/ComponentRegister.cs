using Core.ECS;
using Core.GameData;
using Core.Input;
using Core.Physics.Components;


namespace Editor.Serialization;

public sealed record Entry(
        Type Type,
        Func<World, Entity, bool> Has,
        Action<World, Entity> AddComponent,
        Action<World, Entity> RemoveComponent,
        Action<World, Entity> Draw
        );

public sealed class ComponentRegister
{
    

    private readonly Dictionary<string, Entry> _nameToEntry = new ();
    private readonly Dictionary<Entry, string> _entryToName = new ();


    public ComponentRegister()
    {
        this.Register<Transform>("Transform");
        this.Register<NameComponent>("NameComponent");
        this.Register<Velocity>("Velocity");
        this.Register<Sprite>("Sprite");
        this.Register<InputComponent>("InputComponent");
        this.Register<Collider>("Collider");
        this.Register<Gravity>("Gravity");
    }

    public bool TryGetType(string name, out Entry? entry) => _nameToEntry.TryGetValue(name, out entry);
    
    public bool TryGetName(Entry entry,  out string? name) => _entryToName.TryGetValue(entry, out name);

    public IEnumerable<Entry> GetEntries() => _nameToEntry.Values;
    public void Register<T>(string name) where T : struct, IComponent
    {
        Entry entry = new Entry(
            Type: typeof(T),
            Has: (world, entity) => world.HasComponent<T>(entity),
            AddComponent: (world, entity) => world.AddComponent(entity, new T()),
            RemoveComponent: (world, entity) => world.RemoveComponent<T>(entity),
            Draw: (world, entity) => ComponentDrawer.DrawComponent<T>(ref world.GetComponent<T>(entity))
            );

        _nameToEntry[name] = entry;
        _entryToName[entry] = name;
    }

    

}

