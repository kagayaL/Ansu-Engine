using Core.Attributes;
using Core.ECS;

namespace Core.GameData;

[Hidden]
public struct NameComponent : IComponent
{
    public string Name { get; set; }

    public NameComponent(string name)
    {
        Name = name;
    }
}