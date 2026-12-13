using Core.ECS;

namespace Core.GameData;

public struct NameComponent : IComponent
{
    public string Name { get; set; }

    public NameComponent(string name)
    {
        Name = name;
    }
}