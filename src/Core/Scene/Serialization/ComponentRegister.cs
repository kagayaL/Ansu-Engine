

using Core.GameData;
using Core.Input;
using Core.Physics.Components;

namespace Core.Scene.Serialization;
public sealed class ComponentRegister
{
    private readonly Dictionary<string, Type> _nameToType = new ();
    private readonly Dictionary<Type, string> _typeToName = new ();


    public ComponentRegister()
    {
        this.Register<Transform>("Transform");
        this.Register<NameComponent>("NameComponent");
        this.Register<Velocity>("Velocity");
        this.Register<InputComponent>("InputComponent");
    }

    public bool TryGetType(string name, out Type type) => _nameToType.TryGetValue(name, out type);
    
    public bool TryGetName(Type type,  out string name) => _typeToName.TryGetValue(type, out name);


    public void Register<T>(string name) where T : struct
    {
        _nameToType[name] = typeof (T);
        _typeToName[typeof(T)] = name;
    }

    

}

