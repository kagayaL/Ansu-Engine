using Core.ECS;
using System.Text.Json;

namespace Editor.Serialization;
public sealed class SceneSerializer
{
    private readonly ComponentRegister _register;

    public SceneSerializer()
    {
        _register = new ComponentRegister();
    }

    /*public ComponentData SerializeComponent(IComponent component)
    {
        Type type = component.GetType();
        

        if (!_register.TryGetName(type, out var name))
        {
            throw new InvalidOperationException($"Компонент {type.Name} не зарегестрирован");
        }

        JsonElement elem = JsonSerializer.SerializeToElement(component, type);

        return new ComponentData
        {
            Data = elem,
            Type = name
        };
    }

    public IComponent? DeserializeComponent(ComponentData componentData)
    {
        if (!_register.TryGetType( componentData.Type, out var type))
        {
            throw new 
                InvalidOperationException($"Компонент {componentData.Type} не зарегестрирован");
        }
        var component = JsonSerializer.Deserialize(componentData.Data, type);

        return (IComponent?)component;
    }
*/
    
}

